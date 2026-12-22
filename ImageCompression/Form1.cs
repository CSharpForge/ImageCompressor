using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppSettings = ImageCompression.Properties.Settings;

namespace LoselessImageCompression
{
    public partial class Form1 : Form
    {
        private const int PreviewMaxSide = 4096;

        private static readonly Color DoneColor = Color.FromArgb(0, 120, 60);
        private static readonly Color FailedColor = Color.FromArgb(196, 43, 28);

        private sealed class FileEntry
        {
            public string Path;
            public long Size;
            public CompressionStatus Status;
            public CompressionResult Result;
        }

        private readonly HashSet<string> knownPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private CancellationTokenSource runCancellation;
        private bool running;
        private bool closeWhenStopped;
        private bool outputChosenByUser;
        private bool dragHighlight;
        private int previewVersion;
        private Image previewOriginal;
        private Image previewCompressed;

        public Form1()
        {
            InitializeComponent();
            WireDragAndDrop(this);
        }

        // ------------------------------------------------------------------ startup and shutdown

        private void Form1_Load(object sender, EventArgs e)
        {
            var settings = AppSettings.Default;
            SetQuality(settings.Quality);

            if (!string.IsNullOrWhiteSpace(settings.OutputFolder))
            {
                txtOutput.Text = settings.OutputFolder;
                outputChosenByUser = true;
            }

            FitToScreen();
            ScaleListAndSplit();
            ResizeFileColumn();
            UpdateUi();
        }

        /// <summary>At a large display scale the window could open taller than the screen.</summary>
        private void FitToScreen()
        {
            Size area = Screen.FromControl(this).WorkingArea.Size;
            MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
            if (Width > area.Width || Height > area.Height)
            {
                Size = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
                CenterToScreen();
            }
        }

        /// <summary>Windows Forms doesn't scale list columns or the split, so do it here.</summary>
        private void ScaleListAndSplit()
        {
            float scale = CurrentAutoScaleDimensions.Width / 96f;
            foreach (ColumnHeader column in listFiles.Columns)
            {
                column.Width = (int)Math.Round(column.Width * scale);
            }

            splitContainer.SplitterDistance = (int)Math.Round(splitContainer.SplitterDistance * scale);
            splitContainer.Panel1MinSize = (int)Math.Round(320 * scale);
            splitContainer.Panel2MinSize = (int)Math.Round(200 * scale);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (running)
            {
                var answer = MessageBox.Show(this,
                    "Images are still being compressed. Stop after the current image and close?",
                    "CSharpForge Image Compressor", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                e.Cancel = true;
                if (answer == DialogResult.Yes)
                {
                    closeWhenStopped = true;
                    StopRun();
                }
                return;
            }

            try
            {
                var settings = AppSettings.Default;
                settings.Quality = trackQuality.Value;
                settings.OutputFolder = outputChosenByUser ? txtOutput.Text : "";
                settings.Save();
            }
            catch (Exception)
            {
                // Remembering settings is a convenience; never block closing over it.
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.O && !running)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnAddFiles_Click(sender, EventArgs.Empty);
            }
            else if (e.KeyCode == Keys.Escape && running)
            {
                e.Handled = true;
                StopRun();
            }
        }

        // ------------------------------------------------------------------ adding images

        private void btnAddFiles_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Add images";
                dialog.Filter = ImageCompressorEngine.FileDialogFilter;
                dialog.Multiselect = true;
                var last = AppSettings.Default.LastInputFolder;
                if (!string.IsNullOrWhiteSpace(last) && Directory.Exists(last))
                    dialog.InitialDirectory = last;

                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.FileNames.Length > 0)
                {
                    AppSettings.Default.LastInputFolder = Path.GetDirectoryName(dialog.FileNames[0]);
                    AddPaths(dialog.FileNames);
                }
            }
        }

        private void btnAddFolder_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Add every image in this folder and its subfolders";
                dialog.ShowNewFolderButton = false;
                var last = AppSettings.Default.LastInputFolder;
                if (!string.IsNullOrWhiteSpace(last) && Directory.Exists(last))
                    dialog.SelectedPath = last;

                if (dialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    AppSettings.Default.LastInputFolder = dialog.SelectedPath;
                    AddPaths(new[] { dialog.SelectedPath });
                }
            }
        }

        private void AddPaths(IEnumerable<string> paths)
        {
            if (running)
            {
                lblStatus.Text = "Wait for the current run to finish before adding more images.";
                return;
            }

            int skipped;
            List<string> found;
            UseWaitCursor = true;
            try
            {
                found = ImageCompressorEngine.ExpandPaths(paths, out skipped);
            }
            finally
            {
                UseWaitCursor = false;
            }

            int added = 0, duplicates = 0;
            listFiles.BeginUpdate();
            try
            {
                foreach (var path in found)
                {
                    var fullPath = Path.GetFullPath(path);
                    if (!knownPaths.Add(fullPath))
                    {
                        duplicates++;
                        continue;
                    }

                    long size = 0;
                    try { size = new FileInfo(fullPath).Length; } catch (Exception) { }

                    var entry = new FileEntry { Path = fullPath, Size = size, Status = CompressionStatus.Waiting };
                    var item = new ListViewItem(Path.GetFileName(fullPath)) { Tag = entry, ToolTipText = fullPath };
                    item.SubItems.Add(ImageCompressorEngine.FormatSize(size));
                    item.SubItems.Add("");
                    item.SubItems.Add("");
                    item.SubItems.Add("");
                    ShowEntry(item);
                    listFiles.Items.Add(item);
                    added++;
                }
            }
            finally
            {
                listFiles.EndUpdate();
            }

            if (added > 0 && !outputChosenByUser && string.IsNullOrWhiteSpace(txtOutput.Text))
                txtOutput.Text = Path.Combine(Path.GetDirectoryName(found[0]), "compressed");

            var parts = new List<string>();
            parts.Add(added == 1 ? "Added 1 image." : "Added " + added + " images.");
            if (duplicates > 0)
                parts.Add(duplicates == 1 ? "1 was already in the list." : duplicates + " were already in the list.");
            if (skipped > 0)
                parts.Add(skipped == 1 ? "1 item was skipped because it isn't a supported image." : skipped + " items were skipped because they aren't supported images.");
            if (added == 0 && duplicates == 0 && skipped == 0)
                parts[0] = "No images found there.";
            lblStatus.Text = string.Join(" ", parts);

            if (listFiles.SelectedItems.Count == 0 && listFiles.Items.Count > 0 && added > 0)
                listFiles.Items[listFiles.Items.Count - added].Selected = true;

            UpdateUi();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (running)
                return;
            listFiles.Items.Clear();
            knownPaths.Clear();
            progressBar.Value = 0;
            lblStatus.Text = "Add images to get started.";
            ClearPreview();
            UpdateUi();
        }

        private void RemoveSelected()
        {
            if (running || listFiles.SelectedItems.Count == 0)
                return;

            int firstIndex = listFiles.SelectedIndices[0];
            listFiles.BeginUpdate();
            foreach (ListViewItem item in listFiles.SelectedItems.Cast<ListViewItem>().ToList())
            {
                knownPaths.Remove(((FileEntry)item.Tag).Path);
                listFiles.Items.Remove(item);
            }
            listFiles.EndUpdate();

            if (listFiles.Items.Count > 0)
                listFiles.Items[Math.Min(firstIndex, listFiles.Items.Count - 1)].Selected = true;
            else
                ClearPreview();
            UpdateUi();
        }

        // ------------------------------------------------------------------ drag and drop

        private void WireDragAndDrop(Control control)
        {
            control.AllowDrop = true;
            control.DragEnter += OnDragEnter;
            control.DragOver += OnDragOver;
            control.DragLeave += OnDragLeave;
            control.DragDrop += OnDragDrop;
            foreach (Control child in control.Controls)
                WireDragAndDrop(child);
        }

        private bool CanAcceptDrop(DragEventArgs e)
        {
            return !running && e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop);
        }

        private void OnDragEnter(object sender, DragEventArgs e)
        {
            e.Effect = CanAcceptDrop(e) ? DragDropEffects.Copy : DragDropEffects.None;
            SetDragHighlight(e.Effect == DragDropEffects.Copy);
        }

        private void OnDragOver(object sender, DragEventArgs e)
        {
            e.Effect = CanAcceptDrop(e) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void OnDragLeave(object sender, EventArgs e)
        {
            SetDragHighlight(false);
        }

        private void OnDragDrop(object sender, DragEventArgs e)
        {
            SetDragHighlight(false);
            if (!CanAcceptDrop(e))
                return;
            var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (paths != null && paths.Length > 0)
            {
                Activate();
                AddPaths(paths);
            }
        }

        private void SetDragHighlight(bool on)
        {
            if (dragHighlight == on)
                return;
            dragHighlight = on;
            lblDropTitle.Text = on ? "Release to add these images" : "Drop images or folders here";
            dropPanel.Invalidate();
        }

        private void dropPanel_Paint(object sender, PaintEventArgs e)
        {
            var bounds = dropPanel.ClientRectangle;
            bounds.Width -= 1;
            bounds.Height -= 1;
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedRectangle(bounds, 8))
            {
                if (dragHighlight)
                {
                    using (var fill = new SolidBrush(Color.FromArgb(28, SystemColors.Highlight)))
                        e.Graphics.FillPath(fill, path);
                }
                using (var pen = new Pen(dragHighlight ? SystemColors.Highlight : SystemColors.ControlDark, dragHighlight ? 2f : 1.5f))
                {
                    pen.DashStyle = DashStyle.Dash;
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void dropPanel_Resize(object sender, EventArgs e)
        {
            dropPanel.Invalidate();
        }

        private static GraphicsPath RoundedRectangle(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ------------------------------------------------------------------ list

        private void listFiles_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                e.Handled = true;
                RemoveSelected();
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                e.Handled = true;
                listFiles.BeginUpdate();
                foreach (ListViewItem item in listFiles.Items)
                    item.Selected = true;
                listFiles.EndUpdate();
            }
        }

        private void listFiles_DoubleClick(object sender, EventArgs e)
        {
            var entry = SelectedEntry();
            if (entry == null)
                return;
            var path = entry.Result != null && File.Exists(entry.Result.OutputPath) ? entry.Result.OutputPath : entry.Path;
            TryStart(path);
        }

        private void listFiles_Resize(object sender, EventArgs e)
        {
            ResizeFileColumn();
        }

        private void ResizeFileColumn()
        {
            int others = colBefore.Width + colAfter.Width + colSaved.Width + colStatus.Width;
            int width = listFiles.ClientSize.Width - others - 4;
            colFile.Width = Math.Max(140, width);
        }

        private void listMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var entry = SelectedEntry();
            menuRemove.Enabled = !running && listFiles.SelectedItems.Count > 0;
            menuShowInFolder.Enabled = entry != null && entry.Result != null && File.Exists(entry.Result.OutputPath);
            menuClear.Enabled = !running && listFiles.Items.Count > 0;
        }

        private void menuRemove_Click(object sender, EventArgs e)
        {
            RemoveSelected();
        }

        private void menuShowInFolder_Click(object sender, EventArgs e)
        {
            var entry = SelectedEntry();
            if (entry != null && entry.Result != null && File.Exists(entry.Result.OutputPath))
                TryStart("explorer.exe", "/select,\"" + entry.Result.OutputPath + "\"");
        }

        private FileEntry SelectedEntry()
        {
            return listFiles.SelectedItems.Count == 1 ? (FileEntry)listFiles.SelectedItems[0].Tag : null;
        }

        private static void ShowEntry(ListViewItem item)
        {
            var entry = (FileEntry)item.Tag;
            var result = entry.Result;
            string after = "", saved = "", status;
            Color color = SystemColors.WindowText;

            switch (entry.Status)
            {
                case CompressionStatus.Working:
                    status = "Compressing…";
                    break;
                case CompressionStatus.Compressed:
                    status = "Done";
                    color = DoneColor;
                    break;
                case CompressionStatus.KeptOriginal:
                    status = "Kept original";
                    color = SystemColors.GrayText;
                    break;
                case CompressionStatus.Failed:
                    status = "Failed: " + (result != null ? result.Message : "unknown error");
                    color = FailedColor;
                    break;
                case CompressionStatus.Cancelled:
                    status = "Cancelled";
                    color = SystemColors.GrayText;
                    break;
                default:
                    status = "Waiting";
                    color = SystemColors.GrayText;
                    break;
            }

            if (result != null && (entry.Status == CompressionStatus.Compressed || entry.Status == CompressionStatus.KeptOriginal))
            {
                after = ImageCompressorEngine.FormatSize(result.OutputBytes);
                saved = ImageCompressorEngine.PercentSaved(result.OriginalBytes, result.OutputBytes) + "%";
            }

            item.SubItems[2].Text = after;
            item.SubItems[3].Text = saved;
            item.SubItems[4].Text = status;
            item.ForeColor = color;
            item.ToolTipText = entry.Path +
                (result != null && result.OutputPath != null ? Environment.NewLine + "Saved as " + result.OutputPath : "") +
                (result != null && !string.IsNullOrEmpty(result.Message) ? Environment.NewLine + result.Message : "");
        }

        // ------------------------------------------------------------------ quality

        private void SetQuality(int value)
        {
            value = Math.Max(trackQuality.Minimum, Math.Min(trackQuality.Maximum, value));
            trackQuality.Value = value;
            numQuality.Value = value;
        }

        private void trackQuality_ValueChanged(object sender, EventArgs e)
        {
            if (numQuality.Value != trackQuality.Value)
                numQuality.Value = trackQuality.Value;
            SchedulePreview();
        }

        private void numQuality_ValueChanged(object sender, EventArgs e)
        {
            if (trackQuality.Value != (int)numQuality.Value)
                trackQuality.Value = (int)numQuality.Value;
        }

        // ------------------------------------------------------------------ output folder

        private void btnChangeOutput_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Choose where to save the compressed images";
                dialog.ShowNewFolderButton = true;
                if (Directory.Exists(txtOutput.Text))
                    dialog.SelectedPath = txtOutput.Text;

                if (dialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    txtOutput.Text = dialog.SelectedPath;
                    outputChosenByUser = true;
                    UpdateUi();
                }
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            var folder = txtOutput.Text;
            if (Directory.Exists(folder))
                TryStart("explorer.exe", "\"" + folder + "\"");
            else
                lblStatus.Text = "That folder doesn't exist yet. It's created when you compress.";
        }

        private void TryStart(string fileName, string arguments = null)
        {
            try
            {
                if (arguments == null)
                    Process.Start(fileName);
                else
                    Process.Start(fileName, arguments);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Couldn't open it: " + ex.Message;
            }
        }

        // ------------------------------------------------------------------ compressing

        private async void btnCompress_Click(object sender, EventArgs e)
        {
            if (running)
                return;

            var all = listFiles.Items.Cast<ListViewItem>().ToList();
            if (all.Count == 0)
            {
                lblStatus.Text = "Add some images first.";
                return;
            }

            var folder = txtOutput.Text;
            if (string.IsNullOrWhiteSpace(folder))
            {
                btnChangeOutput_Click(sender, e);
                folder = txtOutput.Text;
                if (string.IsNullOrWhiteSpace(folder))
                    return;
            }

            var queue = all.Where(i => !IsFinished(((FileEntry)i.Tag).Status)).ToList();
            if (queue.Count == 0)
                queue = all; // Everything is done already: compress again, e.g. at a new quality.

            foreach (var item in queue)
            {
                var entry = (FileEntry)item.Tag;
                entry.Status = CompressionStatus.Waiting;
                entry.Result = null;
                ShowEntry(item);
            }

            int quality = trackQuality.Value;
            runCancellation = new CancellationTokenSource();
            var token = runCancellation.Token;
            SetRunning(true);

            progressBar.Minimum = 0;
            progressBar.Maximum = queue.Count;
            progressBar.Value = 0;

            int done = 0, compressed = 0, kept = 0, failed = 0;
            long before = 0, after = 0;

            try
            {
                foreach (var item in queue)
                {
                    if (token.IsCancellationRequested)
                        break;

                    var entry = (FileEntry)item.Tag;
                    entry.Status = CompressionStatus.Working;
                    ShowEntry(item);
                    item.EnsureVisible();
                    lblStatus.Text = string.Format("Compressing {0} of {1}: {2}", done + 1, queue.Count, Path.GetFileName(entry.Path)) +
                                     (before > 0 ? " · " + SavedSummary(before, after) : "");

                    var path = entry.Path;
                    var result = await Task.Run(() => ImageCompressorEngine.CompressFile(path, folder, quality));

                    entry.Result = result;
                    entry.Status = result.Status;
                    ShowEntry(item);

                    switch (result.Status)
                    {
                        case CompressionStatus.Compressed: compressed++; break;
                        case CompressionStatus.KeptOriginal: kept++; break;
                        default: failed++; break;
                    }
                    if (result.Status != CompressionStatus.Failed)
                    {
                        before += result.OriginalBytes;
                        after += result.OutputBytes;
                    }

                    done++;
                    progressBar.Value = done;
                }
            }
            finally
            {
                int cancelled = 0;
                foreach (var item in queue)
                {
                    var entry = (FileEntry)item.Tag;
                    if (entry.Status == CompressionStatus.Waiting || entry.Status == CompressionStatus.Working)
                    {
                        entry.Status = CompressionStatus.Cancelled;
                        ShowEntry(item);
                        cancelled++;
                    }
                }

                runCancellation.Dispose();
                runCancellation = null;
                SetRunning(false);

                lblStatus.Text = FinalSummary(compressed, kept, failed, cancelled, before, after);
                SchedulePreview();

                if (closeWhenStopped)
                    BeginInvoke(new Action(Close));
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            StopRun();
        }

        private void StopRun()
        {
            if (runCancellation != null && !runCancellation.IsCancellationRequested)
            {
                runCancellation.Cancel();
                btnCancel.Enabled = false;
                lblStatus.Text = "Stopping after the current image…";
            }
        }

        private static bool IsFinished(CompressionStatus status)
        {
            return status == CompressionStatus.Compressed || status == CompressionStatus.KeptOriginal;
        }

        private static string SavedSummary(long before, long after)
        {
            return ImageCompressorEngine.FormatSize(Math.Max(0, before - after)) + " saved (" +
                   ImageCompressorEngine.PercentSaved(before, after) + "%)";
        }

        private static string FinalSummary(int compressed, int kept, int failed, int cancelled, long before, long after)
        {
            var parts = new List<string>();
            if (compressed > 0) parts.Add(compressed + " compressed");
            if (kept > 0) parts.Add(kept + " kept as they were");
            if (failed > 0) parts.Add(failed + " failed");
            if (cancelled > 0) parts.Add(cancelled + " cancelled");

            var text = (cancelled > 0 ? "Stopped: " : "Finished: ") + (parts.Count > 0 ? string.Join(", ", parts) : "nothing to do") + ".";
            if (before > 0)
                text += " " + SavedSummary(before, after) + ".";
            if (failed > 0)
                text += " The Status column says why each failed one couldn't be compressed.";
            return text;
        }

        private void SetRunning(bool value)
        {
            running = value;
            UseWaitCursor = false;
            UpdateUi();
        }

        private void UpdateUi()
        {
            int count = listFiles.Items.Count;
            int pending = listFiles.Items.Cast<ListViewItem>().Count(i => !IsFinished(((FileEntry)i.Tag).Status));

            lblEmpty.Visible = count == 0;
            btnAddFiles.Enabled = !running;
            btnAddFolder.Enabled = !running;
            btnClear.Enabled = !running && count > 0;
            btnChangeOutput.Enabled = !running;
            trackQuality.Enabled = !running;
            numQuality.Enabled = !running;
            btnCancel.Enabled = running;
            btnCompress.Enabled = !running && count > 0;

            if (running)
                btnCompress.Text = "Compressing…";
            else if (count == 0)
                btnCompress.Text = "&Compress";
            else if (pending == 0)
                btnCompress.Text = "&Compress again";
            else
                btnCompress.Text = pending == 1 ? "&Compress 1 image" : "&Compress " + pending + " images";
        }

        // ------------------------------------------------------------------ preview

        private void listFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            SchedulePreview();
        }

        private void SchedulePreview()
        {
            previewTimer.Stop();
            previewTimer.Start();
        }

        private void previewTimer_Tick(object sender, EventArgs e)
        {
            previewTimer.Stop();
            UpdatePreview();
        }

        private void chkActualSize_CheckedChanged(object sender, EventArgs e)
        {
            var mode = chkActualSize.Checked ? PictureBoxSizeMode.CenterImage : PictureBoxSizeMode.Zoom;
            picOriginal.SizeMode = mode;
            picCompressed.SizeMode = mode;
        }

        private async void UpdatePreview()
        {
            var entry = SelectedEntry();
            if (entry == null)
            {
                ClearPreview();
                if (listFiles.SelectedItems.Count > 1)
                    lblPreviewOriginal.Text = "Select one image to preview it.";
                return;
            }

            int version = ++previewVersion;
            int quality = trackQuality.Value;
            string path = entry.Path;
            long originalSize = entry.Size;

            lblPreviewOriginal.Text = "Original · " + ImageCompressorEngine.FormatSize(originalSize);
            lblPreviewCompressed.Text = "Quality " + quality + " · working out the size…";

            try
            {
                var preview = await Task.Run(() => BuildPreview(path, quality));
                if (version != previewVersion || IsDisposed)
                {
                    preview.Item1.Dispose();
                    preview.Item2.Dispose();
                    return;
                }

                SetPreviewImages(preview.Item1, preview.Item2);
                long size = preview.Item3;
                lblPreviewCompressed.Text = size < originalSize
                    ? string.Format("Quality {0} · about {1} ({2}% smaller)", quality, ImageCompressorEngine.FormatSize(size), ImageCompressorEngine.PercentSaved(originalSize, size))
                    : string.Format("Quality {0} · {1}, not smaller, so the original would be kept", quality, ImageCompressorEngine.FormatSize(size));
            }
            catch (Exception ex)
            {
                if (version != previewVersion || IsDisposed)
                    return;
                SetPreviewImages(null, null);
                lblPreviewCompressed.Text = "Can't preview this image: " + ImageCompressorEngine.DescribeError(ex);
            }
        }

        private static Tuple<Image, Image, long> BuildPreview(string path, int quality)
        {
            using (var bitmap = ImageCompressorEngine.LoadForJpeg(path))
            {
                var jpeg = ImageCompressorEngine.EncodeJpeg(bitmap, quality);
                Image original = null;
                try
                {
                    original = ScaleDown(bitmap, PreviewMaxSide);
                    using (var stream = new MemoryStream(jpeg))
                    using (var decoded = Image.FromStream(stream))
                    {
                        return Tuple.Create(original, ScaleDown(decoded, PreviewMaxSide), jpeg.LongLength);
                    }
                }
                catch
                {
                    if (original != null)
                        original.Dispose();
                    throw;
                }
            }
        }

        private static Image ScaleDown(Image source, int maxSide)
        {
            double scale = Math.Min(1.0, (double)maxSide / Math.Max(source.Width, source.Height));
            int width = Math.Max(1, (int)Math.Round(source.Width * scale));
            int height = Math.Max(1, (int)Math.Round(source.Height * scale));
            var copy = new Bitmap(width, height);
            using (var g = Graphics.FromImage(copy))
            {
                g.InterpolationMode = scale < 1.0 ? InterpolationMode.HighQualityBicubic : InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(source, new Rectangle(0, 0, width, height));
            }
            return copy;
        }

        private void SetPreviewImages(Image original, Image compressed)
        {
            picOriginal.Image = original;
            picCompressed.Image = compressed;
            DisposePreviewImages();
            previewOriginal = original;
            previewCompressed = compressed;
        }

        private void DisposePreviewImages()
        {
            if (previewOriginal != null && !ReferenceEquals(previewOriginal, picOriginal.Image))
                previewOriginal.Dispose();
            if (previewCompressed != null && !ReferenceEquals(previewCompressed, picCompressed.Image))
                previewCompressed.Dispose();
            previewOriginal = null;
            previewCompressed = null;
        }

        private void ClearPreview()
        {
            previewVersion++;
            var oldOriginal = picOriginal.Image;
            var oldCompressed = picCompressed.Image;
            picOriginal.Image = null;
            picCompressed.Image = null;
            if (oldOriginal != null) oldOriginal.Dispose();
            if (oldCompressed != null) oldCompressed.Dispose();
            previewOriginal = null;
            previewCompressed = null;
            lblPreviewOriginal.Text = "Select an image to preview it before and after.";
            lblPreviewCompressed.Text = "";
        }
    }
}
