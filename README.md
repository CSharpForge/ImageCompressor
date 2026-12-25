# CSharpForge Image Compressor

A small Windows desktop app (WinForms, .NET Framework 4.8) for batch-compressing images.

Add images (drag and drop files or whole folders, or browse), pick a quality, and it saves a
compressed `.jpg` copy of each one in an output folder. Your originals are never changed, and
existing files are never overwritten: if a name is taken, ` (2)`, ` (3)` and so on is added. If
the compressed copy would be larger than the original, the original is copied through unchanged
instead.

<a href="https://apps.microsoft.com/detail/9N64GR06588V">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://get.microsoft.com/images/en-us%20light.svg">
    <img src="https://get.microsoft.com/images/en-us%20dark.svg" alt="Get CSharpForge Image Compressor from Microsoft" width="200">
  </picture>
</a>

## Features

- Drag and drop images or folders (subfolders included), or use Add files / Add folder
- Supported input formats: `.jpg`, `.jpeg`, `.png`, `.gif`, `.tif`, `.tiff`, `.bmp` (any letter case)
- Quality slider from 1 (smallest files) to 100 (best quality), default 80
- Before and after preview of the selected image, with the size it would end up at, and a
  100% zoom to check for compression artefacts
- Results for every file: size before and after, percent saved, and a plain reason for any failure,
  plus a running total of space saved
- Runs in the background with real progress and a Cancel button (Esc)
- Photos are turned the right way up using their EXIF orientation; transparent areas become white
- Remembers your quality and output folder between runs
- Sharp on high-DPI screens, keyboard shortcuts (Ctrl+O to add files, Delete to remove,
  Alt + underlined letter for buttons) and screen reader names on the main controls

Note: the compressed copy doesn't keep the original's metadata (camera details, GPS location).
Animated GIFs and multi-page TIFFs are saved as their first frame or page.

## Building from source

Requirements:

- Windows
- Visual Studio 2019+ (or the MSBuild / Build Tools equivalent) with the
  ".NET desktop development" workload

Open `ImageCompression.sln` in Visual Studio and build, or from a Developer Command Prompt:

```
msbuild ImageCompression.sln /p:Configuration=Release /p:Platform="Any CPU"
```

The compiled app will be in `ImageCompression\bin\Release\`.

A build check runs on every pull request (`.github/workflows/build.yml`) and keeps the compiled
app as a downloadable artifact on the run's page.

## Releases

Releases make themselves. Every push to `main` that changes the app (not just documents or
workflows) is built, gets the next version number (`1.0.0` becomes `1.0.1`) and is published on
the [Releases](../../releases) page by `.github/workflows/release.yml`. If something fails,
nothing is released. For a bigger step (`1.1.0` or `2.0.0`), run the Release workflow by hand from
the Actions tab and pick `minor` or `major`.

## Microsoft Store

`.github/workflows/store.yml` packages the app as an MSIX and sends it to the Microsoft Store
with Microsoft's [Store Developer CLI](https://learn.microsoft.com/windows/apps/publish/msstore-dev-cli/github-actions).
Every new release is packaged (`1.2.3` as `1.2.3.0`) and sent for certification.
You can also run it by hand from the Actions tab, which by default leaves the submission as a
draft in Partner Center. It does nothing until `STORE_IDENTITY_NAME` is set, and with the identity
variables set but no `STORE_PRODUCT_ID` it only builds the package and keeps it on the run's page.

The package isn't signed here: the Store signs MSIX packages itself.

### One-time setup

1. **Let GitHub reach Partner Center.** In Partner Center, under Account settings > User
   management > Microsoft Entra applications, add (or create) an Entra app and give it the
   **Manager** role. In the Entra admin center, create a client secret for that app.
2. **Add these secrets** (Settings > Secrets and variables > Actions > Secrets; organization
   secrets work too, so both apps can share them):
   - `AZURE_AD_TENANT_ID`: the Entra tenant ID
   - `AZURE_AD_APPLICATION_CLIENT_ID`: the app's Application (client) ID
   - `AZURE_AD_APPLICATION_SECRET`: the client secret
   - `SELLER_ID`: your Seller ID from Partner Center (Account settings > Legal info > Developer)
3. **Add these variables** (same page, Variables tab). The identity values are in Partner Center
   under your app > Product management > Product identity, and must match exactly:
   - `STORE_PRODUCT_ID`: the Store ID (12 characters, starts with `9`)
   - `STORE_IDENTITY_NAME`: Package/Identity/Name
   - `STORE_PUBLISHER`: Package/Identity/Publisher (starts with `CN=`)
   - `STORE_PUBLISHER_DISPLAY_NAME`: Package/Properties/PublisherDisplayName
   - `STORE_DISPLAY_NAME`: the app name you reserved in Partner Center
   - `STORE_ARCH` (optional): `x86,x64` by default, packed as an `.msixbundle`. Keep at least two:
     the live app is a bundle, and the Store then only accepts bundles
4. **Turn on GitHub Actions** for this repository if it's off.

Microsoft only lets an app be updated this way once it's live in the Store. For a brand-new app,
reserve the name in Partner Center, set the identity variables (everything except
`STORE_PRODUCT_ID`), run the workflow by hand, and upload the `.msix` from the run's page in your
first Partner Center submission. After that one is live, add `STORE_PRODUCT_ID`.

### Releasing

- The version must be higher than the one live in the Store, and the Store only accepts a last
  part of `0` (the workflow makes `v1.2.3` into `1.2.3.0`).
- The Store's automated publishing works for free apps only.
- Store listing text and screenshots stay as they are in Partner Center; only the package changes.

## Privacy

The app works entirely on your PC and sends nothing over the internet. See the [privacy policy](PRIVACY.md).
