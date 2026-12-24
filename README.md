<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/banner-dark.png">
    <img src="docs/images/banner-light.png" width="820" alt="Resume Portfolio: Renders a structured resume with experience, education, skills, projects and strengths.">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-512bd4?logo=dotnet&logoColor=white" alt=".NET">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-6e7681" alt="ASP.NET Core">
</p>

<p align="center">
  <a href="#see-it-in-action">See it in action</a> ·
  <a href="#main-features">Features</a> ·
  <a href="#build-and-run">Build and run</a>
</p>

Renders a structured resume with experience, education, skills, projects and strengths.

## See it in action

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/home.png" width="400" alt="Dark mode: The resume with its Light Mode switch and Print Resume button."></td>
    <td align="center" width="50%"><img src="docs/screenshots/full.png" width="400" alt="The full page: Summary, education, skills and strengths."></td>
  </tr>
  <tr>
    <td align="center"><b>Dark mode.</b> The resume with its Light Mode switch and Print Resume button.</td>
    <td align="center"><b>The full page.</b> Summary, education, skills and strengths.</td>
  </tr>
</table>

<details>
<summary><b>About these pictures</b></summary>

- The pictures come from the real pages, running on a local computer.
- The page is filled with sample text.

</details>

## Main features

Renders a structured resume with experience, education, skills, projects and strengths.

Original personal details are replaced with fictional placeholders; content is hard-coded.

## Build and run

### Prerequisites and setup

Install a .NET SDK compatible with the target framework listed in the technical notes.  Clone the repository and run commands from its root.

#### Restore dependencies

```powershell
dotnet restore "CV/CV.csproj"
```

Declared dependencies:

Only framework-provided libraries are declared.

#### Build

```powershell
dotnet build "CV/CV.csproj"
```

#### Tests

No automated test project is included. A successful build is not a functional test.

#### Run

```powershell
dotnet run --project "CV/CV.csproj" --no-launch-profile
```

### Good to know

- The Bootstrap and jQuery files these pages link to are not stored in this repository, so a fresh clone looks unstyled. The pictures use the standard copies from the .NET template. To get the same look, run `dotnet new mvc -o ../template` and copy its `wwwroot/lib` folder into the project's `wwwroot`.

<details>
<summary><b>Technical notes</b></summary>

### Technology and architecture

- Language: C#.
- Framework: ASP.NET Core MVC.
- Application type: Web application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `CV/Program.cs`.

### Important structure

- `CV.sln`
- `CV/CV.csproj`
- `CV/Controllers/`
- `CV/Models/`
- `CV/Views/`

### Environment and local configuration

No required environment variables are read by the implemented code.

Configuration files: `CV/appsettings.Development.json`, `CV/appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

### Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

### Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

### Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

</details>
