# Releasing C# Workbench

Pushing a version tag runs the [Package Extension workflow](workflows/package.yml). It publishes the same
verified Windows and Linux VSIX files to GitHub Releases and then to the VS Code Marketplace.

| Trigger | Actions artifacts | GitHub Release | Marketplace |
| --- | --- | --- | --- |
| Push a branch | No | No | No |
| Run the workflow on a branch | Yes | No | No |
| Run the workflow manually on a matching tag | Yes | Yes | No |
| Push a matching `v*` tag | Yes | Yes | Yes |

## Set up Marketplace access

Create a [Marketplace token](https://code.visualstudio.com/api/working-with-extensions/publishing-extension#get-a-personal-access-token)
with Marketplace **Manage** permission for an account that can publish under `zeco`. Save it as `VSCE_PAT`
in the repository's [Actions secrets](https://github.com/rcrxy/csharp-workbench/settings/secrets/actions).

## Prepare the version

1. Update `package.json` and `package-lock.json` together. Use `npm run patch` or `npm run minor` only
   when a version bump is needed. Neither command creates a commit or tag.
2. Update [CHANGELOG.md](../CHANGELOG.md) and commit the release changes.
3. For a dry run, select a **branch** in [Run workflow](https://github.com/rcrxy/csharp-workbench/actions/workflows/package.yml).
   Check both platform artifacts before tagging the release commit.

## Publish a release

From the repository root, check that HEAD is the intended release commit and the working tree is clean.
Run the following PowerShell commands to create and push the version tag.

```powershell
$version = node -p "require('./package.json').version"
git tag "v$version" HEAD
if ($LASTEXITCODE -eq 0) { git push origin "refs/tags/v$version" }
```

Actions runs `npm run pretest` and verifies that the tag matches the package version. Windows and Linux runners
build and smoke-test the bundled formatter, then package the extension. After checking both VSIX files,
Actions creates or updates the [GitHub Release](https://github.com/rcrxy/csharp-workbench/releases).
The Marketplace job then uploads both artifacts with `vsce publish --packagePath`.
Check both targets for `zeco.csharp-workbench` in the [publisher dashboard](https://marketplace.visualstudio.com/manage/publishers/zeco).

## Retry a failed release

If Marketplace publishing fails, the GitHub Release remains available. Correct the credentials if needed, then
choose **Re-run failed jobs** on the original tag push. The CLI skips targets already published for that version.
Starting a new manual run does not trigger Marketplace publishing.

Rerunning the GitHub Release job replaces matching VSIX assets. For a code fix, prepare a new version and tag.
