namespace LoselessImageCompression
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposePreviewImages();
                if (components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.dropPanel = new System.Windows.Forms.Panel();
            this.dropLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblDropTitle = new System.Windows.Forms.Label();
            this.lblDropHint = new System.Windows.Forms.Label();
            this.dropButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddFiles = new System.Windows.Forms.Button();
            this.btnAddFolder = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.listFiles = new System.Windows.Forms.ListView();
            this.colFile = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBefore = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAfter = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSaved = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.menuShowInFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.previewLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblPreviewOriginal = new System.Windows.Forms.Label();
            this.picOriginal = new System.Windows.Forms.PictureBox();
            this.lblPreviewCompressed = new System.Windows.Forms.Label();
            this.picCompressed = new System.Windows.Forms.PictureBox();
            this.chkActualSize = new System.Windows.Forms.CheckBox();
            this.qualityLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblQuality = new System.Windows.Forms.Label();
            this.trackQuality = new System.Windows.Forms.TrackBar();
            this.numQuality = new System.Windows.Forms.NumericUpDown();
            this.qualityHints = new System.Windows.Forms.TableLayoutPanel();
            this.lblSmaller = new System.Windows.Forms.Label();
            this.lblBetter = new System.Windows.Forms.Label();
            this.outputLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblSaveTo = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.btnChangeOutput = new System.Windows.Forms.Button();
            this.lblOutputHint = new System.Windows.Forms.Label();
            this.progressLayout = new System.Windows.Forms.TableLayoutPanel();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.buttonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCompress = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.previewTimer = new System.Windows.Forms.Timer(this.components);
            this.mainLayout.SuspendLayout();
            this.dropPanel.SuspendLayout();
            this.dropLayout.SuspendLayout();
            this.dropButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.listMenu.SuspendLayout();
            this.previewLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCompressed)).BeginInit();
            this.qualityLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackQuality)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuality)).BeginInit();
            this.qualityHints.SuspendLayout();
            this.outputLayout.SuspendLayout();
            this.progressLayout.SuspendLayout();
            this.buttonsPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // mainLayout
            //
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.dropPanel, 0, 0);
            this.mainLayout.Controls.Add(this.splitContainer, 0, 1);
            this.mainLayout.Controls.Add(this.qualityLayout, 0, 2);
            this.mainLayout.Controls.Add(this.outputLayout, 0, 3);
            this.mainLayout.Controls.Add(this.progressLayout, 0, 4);
            this.mainLayout.Controls.Add(this.buttonsPanel, 0, 5);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(12);
            this.mainLayout.RowCount = 6;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.mainLayout.Size = new System.Drawing.Size(960, 660);
            this.mainLayout.TabIndex = 0;
            //
            // dropPanel
            //
            this.dropPanel.Controls.Add(this.dropLayout);
            this.dropPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dropPanel.Name = "dropPanel";
            this.dropPanel.Padding = new System.Windows.Forms.Padding(12, 8, 8, 8);
            this.dropPanel.TabIndex = 0;
            this.dropPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.dropPanel_Paint);
            this.dropPanel.Resize += new System.EventHandler(this.dropPanel_Resize);
            //
            // dropLayout
            //
            this.dropLayout.ColumnCount = 2;
            this.dropLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dropLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.dropLayout.Controls.Add(this.lblDropTitle, 0, 0);
            this.dropLayout.Controls.Add(this.lblDropHint, 0, 1);
            this.dropLayout.Controls.Add(this.dropButtons, 1, 0);
            this.dropLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dropLayout.Name = "dropLayout";
            this.dropLayout.RowCount = 2;
            this.dropLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.dropLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.dropLayout.SetRowSpan(this.dropButtons, 2);
            this.dropLayout.TabIndex = 0;
            //
            // lblDropTitle
            //
            this.lblDropTitle.AutoSize = true;
            this.lblDropTitle.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblDropTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblDropTitle.Name = "lblDropTitle";
            this.lblDropTitle.TabIndex = 0;
            this.lblDropTitle.Text = "Drop images or folders here";
            //
            // lblDropHint
            //
            this.lblDropHint.AutoSize = true;
            this.lblDropHint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblDropHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDropHint.Name = "lblDropHint";
            this.lblDropHint.TabIndex = 1;
            this.lblDropHint.Text = "JPG, PNG, GIF, TIFF and BMP. Folders include their subfolders.";
            //
            // dropButtons
            //
            this.dropButtons.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.dropButtons.AutoSize = true;
            this.dropButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.dropButtons.Controls.Add(this.btnAddFiles);
            this.dropButtons.Controls.Add(this.btnAddFolder);
            this.dropButtons.Controls.Add(this.btnClear);
            this.dropButtons.Name = "dropButtons";
            this.dropButtons.WrapContents = false;
            this.dropButtons.TabIndex = 2;
            //
            // btnAddFiles
            //
            this.btnAddFiles.AutoSize = true;
            this.btnAddFiles.MinimumSize = new System.Drawing.Size(96, 30);
            this.btnAddFiles.Name = "btnAddFiles";
            this.btnAddFiles.TabIndex = 0;
            this.btnAddFiles.Text = "&Add files…";
            this.toolTip.SetToolTip(this.btnAddFiles, "Choose images to compress (Ctrl+O)");
            this.btnAddFiles.UseVisualStyleBackColor = true;
            this.btnAddFiles.Click += new System.EventHandler(this.btnAddFiles_Click);
            //
            // btnAddFolder
            //
            this.btnAddFolder.AutoSize = true;
            this.btnAddFolder.MinimumSize = new System.Drawing.Size(96, 30);
            this.btnAddFolder.Name = "btnAddFolder";
            this.btnAddFolder.TabIndex = 1;
            this.btnAddFolder.Text = "Add &folder…";
            this.toolTip.SetToolTip(this.btnAddFolder, "Add every image in a folder and its subfolders");
            this.btnAddFolder.UseVisualStyleBackColor = true;
            this.btnAddFolder.Click += new System.EventHandler(this.btnAddFolder_Click);
            //
            // btnClear
            //
            this.btnClear.AutoSize = true;
            this.btnClear.MinimumSize = new System.Drawing.Size(96, 30);
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "C&lear list";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Size = new System.Drawing.Size(936, 380);
            this.splitContainer.SplitterDistance = 580;
            this.splitContainer.Panel1.Controls.Add(this.lblEmpty);
            this.splitContainer.Panel1.Controls.Add(this.listFiles);
            this.splitContainer.Panel2.Controls.Add(this.previewLayout);
            this.splitContainer.TabIndex = 1;
            //
            // lblEmpty
            //
            this.lblEmpty.BackColor = System.Drawing.SystemColors.Window;
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.TabIndex = 1;
            this.lblEmpty.Text = "No images yet\r\n\r\nDrop images or folders here, or choose Add files.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // listFiles
            //
            this.listFiles.AccessibleName = "Images to compress";
            this.listFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFile,
            this.colBefore,
            this.colAfter,
            this.colSaved,
            this.colStatus});
            this.listFiles.ContextMenuStrip = this.listMenu;
            this.listFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listFiles.FullRowSelect = true;
            this.listFiles.HideSelection = false;
            this.listFiles.Name = "listFiles";
            this.listFiles.ShowItemToolTips = true;
            this.listFiles.TabIndex = 0;
            this.listFiles.UseCompatibleStateImageBehavior = false;
            this.listFiles.View = System.Windows.Forms.View.Details;
            this.listFiles.SelectedIndexChanged += new System.EventHandler(this.listFiles_SelectedIndexChanged);
            this.listFiles.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listFiles_KeyDown);
            this.listFiles.DoubleClick += new System.EventHandler(this.listFiles_DoubleClick);
            this.listFiles.Resize += new System.EventHandler(this.listFiles_Resize);
            //
            // colFile
            //
            this.colFile.Text = "File";
            this.colFile.Width = 220;
            //
            // colBefore
            //
            this.colBefore.Text = "Before";
            this.colBefore.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colBefore.Width = 72;
            //
            // colAfter
            //
            this.colAfter.Text = "After";
            this.colAfter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colAfter.Width = 72;
            //
            // colSaved
            //
            this.colSaved.Text = "Saved";
            this.colSaved.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colSaved.Width = 56;
            //
            // colStatus
            //
            this.colStatus.Text = "Status";
            this.colStatus.Width = 150;
            //
            // listMenu
            //
            this.listMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuRemove,
            this.menuShowInFolder,
            this.menuClear});
            this.listMenu.Name = "listMenu";
            this.listMenu.Opening += new System.ComponentModel.CancelEventHandler(this.listMenu_Opening);
            //
            // menuRemove
            //
            this.menuRemove.Name = "menuRemove";
            this.menuRemove.ShortcutKeyDisplayString = "Del";
            this.menuRemove.Text = "&Remove from list";
            this.menuRemove.Click += new System.EventHandler(this.menuRemove_Click);
            //
            // menuShowInFolder
            //
            this.menuShowInFolder.Name = "menuShowInFolder";
            this.menuShowInFolder.Text = "&Show compressed file";
            this.menuShowInFolder.Click += new System.EventHandler(this.menuShowInFolder_Click);
            //
            // menuClear
            //
            this.menuClear.Name = "menuClear";
            this.menuClear.Text = "C&lear list";
            this.menuClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // previewLayout
            //
            this.previewLayout.ColumnCount = 1;
            this.previewLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.previewLayout.Controls.Add(this.lblPreviewOriginal, 0, 0);
            this.previewLayout.Controls.Add(this.picOriginal, 0, 1);
            this.previewLayout.Controls.Add(this.lblPreviewCompressed, 0, 2);
            this.previewLayout.Controls.Add(this.picCompressed, 0, 3);
            this.previewLayout.Controls.Add(this.chkActualSize, 0, 4);
            this.previewLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewLayout.Name = "previewLayout";
            this.previewLayout.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.previewLayout.RowCount = 5;
            this.previewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.previewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.previewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.previewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.previewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.previewLayout.TabIndex = 0;
            //
            // lblPreviewOriginal
            //
            this.lblPreviewOriginal.AutoSize = true;
            this.lblPreviewOriginal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreviewOriginal.Name = "lblPreviewOriginal";
            this.lblPreviewOriginal.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPreviewOriginal.TabIndex = 0;
            this.lblPreviewOriginal.Text = "Select an image to preview it before and after.";
            //
            // picOriginal
            //
            this.picOriginal.AccessibleName = "Original image preview";
            this.picOriginal.BackColor = System.Drawing.SystemColors.ControlLight;
            this.picOriginal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picOriginal.Name = "picOriginal";
            this.picOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOriginal.TabStop = false;
            //
            // lblPreviewCompressed
            //
            this.lblPreviewCompressed.AutoSize = true;
            this.lblPreviewCompressed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreviewCompressed.Name = "lblPreviewCompressed";
            this.lblPreviewCompressed.Padding = new System.Windows.Forms.Padding(0, 8, 0, 4);
            this.lblPreviewCompressed.TabIndex = 2;
            //
            // picCompressed
            //
            this.picCompressed.AccessibleName = "Compressed image preview";
            this.picCompressed.BackColor = System.Drawing.SystemColors.ControlLight;
            this.picCompressed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCompressed.Name = "picCompressed";
            this.picCompressed.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCompressed.TabStop = false;
            // 
            // chkActualSize
            // 
            this.chkActualSize.AutoSize = true;
            this.chkActualSize.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.chkActualSize.Name = "chkActualSize";
            this.chkActualSize.TabIndex = 4;
            this.chkActualSize.Text = "Show actual &pixels (100% zoom)";
            this.toolTip.SetToolTip(this.chkActualSize, "Compare the centre of both images at full size, where compression artefacts show");
            this.chkActualSize.UseVisualStyleBackColor = true;
            this.chkActualSize.CheckedChanged += new System.EventHandler(this.chkActualSize_CheckedChanged);
            //
            // qualityLayout
            //
            this.qualityLayout.AutoSize = true;
            this.qualityLayout.ColumnCount = 3;
            this.qualityLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.qualityLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.qualityLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.qualityLayout.Controls.Add(this.lblQuality, 0, 0);
            this.qualityLayout.Controls.Add(this.trackQuality, 1, 0);
            this.qualityLayout.Controls.Add(this.numQuality, 2, 0);
            this.qualityLayout.Controls.Add(this.qualityHints, 1, 1);
            this.qualityLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.qualityLayout.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.qualityLayout.Name = "qualityLayout";
            this.qualityLayout.RowCount = 2;
            this.qualityLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.qualityLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.qualityLayout.TabIndex = 2;
            //
            // lblQuality
            //
            this.lblQuality.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblQuality.AutoSize = true;
            this.lblQuality.Name = "lblQuality";
            this.lblQuality.TabIndex = 0;
            this.lblQuality.Text = "&Quality";
            //
            // trackQuality
            //
            this.trackQuality.AccessibleName = "Quality";
            this.trackQuality.AccessibleDescription = "Lower values make smaller files, higher values keep more detail";
            this.trackQuality.AutoSize = false;
            this.trackQuality.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trackQuality.Height = 32;
            this.trackQuality.LargeChange = 10;
            this.trackQuality.Maximum = 100;
            this.trackQuality.Minimum = 1;
            this.trackQuality.Name = "trackQuality";
            this.trackQuality.TabIndex = 1;
            this.trackQuality.TickFrequency = 10;
            this.trackQuality.Value = 80;
            this.trackQuality.ValueChanged += new System.EventHandler(this.trackQuality_ValueChanged);
            //
            // numQuality
            //
            this.numQuality.AccessibleName = "Quality value";
            this.numQuality.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.numQuality.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuality.Name = "numQuality";
            this.numQuality.Size = new System.Drawing.Size(60, 23);
            this.numQuality.TabIndex = 2;
            this.numQuality.Value = new decimal(new int[] { 80, 0, 0, 0 });
            this.numQuality.ValueChanged += new System.EventHandler(this.numQuality_ValueChanged);
            //
            // qualityHints
            //
            this.qualityHints.AutoSize = true;
            this.qualityHints.ColumnCount = 2;
            this.qualityHints.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.qualityHints.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.qualityHints.Controls.Add(this.lblSmaller, 0, 0);
            this.qualityHints.Controls.Add(this.lblBetter, 1, 0);
            this.qualityHints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.qualityHints.Margin = new System.Windows.Forms.Padding(0);
            this.qualityHints.Name = "qualityHints";
            this.qualityHints.RowCount = 1;
            this.qualityHints.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.qualityHints.TabIndex = 3;
            //
            // lblSmaller
            //
            this.lblSmaller.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSmaller.AutoSize = true;
            this.lblSmaller.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSmaller.Name = "lblSmaller";
            this.lblSmaller.Text = "Smaller files";
            //
            // lblBetter
            //
            this.lblBetter.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblBetter.AutoSize = true;
            this.lblBetter.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblBetter.Name = "lblBetter";
            this.lblBetter.Text = "Better quality";
            //
            // outputLayout
            //
            this.outputLayout.AutoSize = true;
            this.outputLayout.ColumnCount = 3;
            this.outputLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.outputLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.outputLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.outputLayout.Controls.Add(this.lblSaveTo, 0, 0);
            this.outputLayout.Controls.Add(this.txtOutput, 1, 0);
            this.outputLayout.Controls.Add(this.btnChangeOutput, 2, 0);
            this.outputLayout.Controls.Add(this.lblOutputHint, 1, 1);
            this.outputLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outputLayout.Name = "outputLayout";
            this.outputLayout.RowCount = 2;
            this.outputLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.outputLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.outputLayout.SetColumnSpan(this.lblOutputHint, 2);
            this.outputLayout.TabIndex = 3;
            //
            // lblSaveTo
            //
            this.lblSaveTo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSaveTo.AutoSize = true;
            this.lblSaveTo.Name = "lblSaveTo";
            this.lblSaveTo.TabIndex = 0;
            this.lblSaveTo.Text = "&Save to";
            //
            // txtOutput
            //
            this.txtOutput.AccessibleName = "Output folder";
            this.txtOutput.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.TabIndex = 1;
            //
            // btnChangeOutput
            //
            this.btnChangeOutput.AutoSize = true;
            this.btnChangeOutput.MinimumSize = new System.Drawing.Size(96, 30);
            this.btnChangeOutput.Name = "btnChangeOutput";
            this.btnChangeOutput.TabIndex = 2;
            this.btnChangeOutput.Text = "C&hange…";
            this.btnChangeOutput.UseVisualStyleBackColor = true;
            this.btnChangeOutput.Click += new System.EventHandler(this.btnChangeOutput_Click);
            //
            // lblOutputHint
            //
            this.lblOutputHint.AutoSize = true;
            this.lblOutputHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblOutputHint.Name = "lblOutputHint";
            this.lblOutputHint.TabIndex = 3;
            this.lblOutputHint.Text = "Compressed copies are saved as .jpg. Your originals are never changed, and existing files are never overwritten.";
            //
            // progressLayout
            //
            this.progressLayout.AutoSize = true;
            this.progressLayout.ColumnCount = 1;
            this.progressLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.progressLayout.Controls.Add(this.progressBar, 0, 0);
            this.progressLayout.Controls.Add(this.lblStatus, 0, 1);
            this.progressLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressLayout.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.progressLayout.Name = "progressLayout";
            this.progressLayout.RowCount = 2;
            this.progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.progressLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.progressLayout.TabIndex = 4;
            //
            // progressBar
            //
            this.progressBar.AccessibleName = "Progress";
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBar.Height = 18;
            this.progressBar.Name = "progressBar";
            this.progressBar.TabIndex = 0;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Add images to get started.";
            //
            // buttonsPanel
            //
            this.buttonsPanel.AutoSize = true;
            this.buttonsPanel.Controls.Add(this.btnCompress);
            this.buttonsPanel.Controls.Add(this.btnCancel);
            this.buttonsPanel.Controls.Add(this.btnOpenFolder);
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.TabIndex = 5;
            this.buttonsPanel.WrapContents = false;
            //
            // btnCompress
            //
            this.btnCompress.AutoSize = true;
            this.btnCompress.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnCompress.MinimumSize = new System.Drawing.Size(150, 34);
            this.btnCompress.Name = "btnCompress";
            this.btnCompress.TabIndex = 0;
            this.btnCompress.Text = "&Compress";
            this.btnCompress.UseVisualStyleBackColor = true;
            this.btnCompress.Click += new System.EventHandler(this.btnCompress_Click);
            //
            // btnCancel
            //
            this.btnCancel.AutoSize = true;
            this.btnCancel.Enabled = false;
            this.btnCancel.MinimumSize = new System.Drawing.Size(96, 34);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.toolTip.SetToolTip(this.btnCancel, "Stop after the current image (Esc)");
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnOpenFolder
            //
            this.btnOpenFolder.AutoSize = true;
            this.btnOpenFolder.MinimumSize = new System.Drawing.Size(110, 34);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.TabIndex = 2;
            this.btnOpenFolder.Text = "&Open folder";
            this.toolTip.SetToolTip(this.btnOpenFolder, "Open the folder the compressed images are saved to");
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            //
            // previewTimer
            //
            this.previewTimer.Interval = 250;
            this.previewTimer.Tick += new System.EventHandler(this.previewTimer_Tick);
            //
            // Form1
            //
            this.AllowDrop = true;
            // The font comes first: set after AutoScaleDimensions, it cancels the scaling.
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(960, 660);
            this.Controls.Add(this.mainLayout);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(760, 560);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CSharpForge Image Compressor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.mainLayout.ResumeLayout(false);
            this.mainLayout.PerformLayout();
            this.dropPanel.ResumeLayout(false);
            this.dropLayout.ResumeLayout(false);
            this.dropLayout.PerformLayout();
            this.dropButtons.ResumeLayout(false);
            this.dropButtons.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.listMenu.ResumeLayout(false);
            this.previewLayout.ResumeLayout(false);
            this.previewLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCompressed)).EndInit();
            this.qualityLayout.ResumeLayout(false);
            this.qualityLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackQuality)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuality)).EndInit();
            this.qualityHints.ResumeLayout(false);
            this.qualityHints.PerformLayout();
            this.outputLayout.ResumeLayout(false);
            this.outputLayout.PerformLayout();
            this.progressLayout.ResumeLayout(false);
            this.progressLayout.PerformLayout();
            this.buttonsPanel.ResumeLayout(false);
            this.buttonsPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel dropPanel;
        private System.Windows.Forms.TableLayoutPanel dropLayout;
        private System.Windows.Forms.Label lblDropTitle;
        private System.Windows.Forms.Label lblDropHint;
        private System.Windows.Forms.FlowLayoutPanel dropButtons;
        private System.Windows.Forms.Button btnAddFiles;
        private System.Windows.Forms.Button btnAddFolder;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.ListView listFiles;
        private System.Windows.Forms.ColumnHeader colFile;
        private System.Windows.Forms.ColumnHeader colBefore;
        private System.Windows.Forms.ColumnHeader colAfter;
        private System.Windows.Forms.ColumnHeader colSaved;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ContextMenuStrip listMenu;
        private System.Windows.Forms.ToolStripMenuItem menuRemove;
        private System.Windows.Forms.ToolStripMenuItem menuShowInFolder;
        private System.Windows.Forms.ToolStripMenuItem menuClear;
        private System.Windows.Forms.TableLayoutPanel previewLayout;
        private System.Windows.Forms.Label lblPreviewOriginal;
        private System.Windows.Forms.PictureBox picOriginal;
        private System.Windows.Forms.Label lblPreviewCompressed;
        private System.Windows.Forms.PictureBox picCompressed;
        private System.Windows.Forms.CheckBox chkActualSize;
        private System.Windows.Forms.TableLayoutPanel qualityLayout;
        private System.Windows.Forms.Label lblQuality;
        private System.Windows.Forms.TrackBar trackQuality;
        private System.Windows.Forms.NumericUpDown numQuality;
        private System.Windows.Forms.TableLayoutPanel qualityHints;
        private System.Windows.Forms.Label lblSmaller;
        private System.Windows.Forms.Label lblBetter;
        private System.Windows.Forms.TableLayoutPanel outputLayout;
        private System.Windows.Forms.Label lblSaveTo;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Button btnChangeOutput;
        private System.Windows.Forms.Label lblOutputHint;
        private System.Windows.Forms.TableLayoutPanel progressLayout;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel buttonsPanel;
        private System.Windows.Forms.Button btnCompress;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Timer previewTimer;
    }
}
