# C# CRD test repo

## Prerequisites

* [Pulumi CLI](https://www.pulumi.com/docs/get-started/download-install/)
* [CRD2Pulumi](https://github.com/pulumi/crd2pulumi?tab=readme-ov-file#building-and-installation)

## Steps

1. Clone this repo: `git clone https://github.com/pierskarsenbarg/csharp-apply-issue-crd`
1. Change directory: `cd csharp-apply-issue-crd`
1. Generate CRD code: `crd2pulumi -d crd.yaml`
1. Create stack: `pulumi stack init dev`
1. Deploy: `pulumi up`
