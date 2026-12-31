# Play.Identity

Play Economy Identity microservice.

## Create and publish the nuget package

```pwsh
$version="1.0.1"
$owner="dotnet-play-microservices"
$gh_pat="[PAT HERE]"

dotnet pack src\Play.Identity.Contracts\ --configuration Release -p:PackageVersion=$version -p:RepositoryUrl=https://github.com/$owner/play.identity -o ..\packages

dotnet nuget push ..\packages\Play.Identity.Contracts.$version.nupkg --api-key $gh_pat --source "github"
```
