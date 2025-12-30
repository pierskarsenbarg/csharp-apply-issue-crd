using System.Collections.Generic;
using Pulumi;
using Pulumi.Crds.Stable.V1;
using Pulumi.Kubernetes.Types.Inputs.Meta.V1;
using Pulumi.Kubernetes.Types.Inputs.Stable.V1;

return await Deployment.RunAsync(() =>
{
    var ns = new Pulumi.Kubernetes.Core.V1.Namespace("ns");

    var crdDefinition = new Pulumi.Kubernetes.Yaml.ConfigFile("crd", new()
    {
        File = "./crd.yaml"
    });

    var ct = new CronTab("ct", new CronTabArgs()
    {
        Metadata = new ObjectMetaArgs
        {
            Namespace = ns.Metadata.Apply(x => x.Name)
        },
        Spec = new CronTabSpecArgs
        {
            CronSpec = "*/5 * * * *",
            Image = "pierskarsenbarg/hello-world-app"
        }
    }, new CustomResourceOptions()
    {
        DependsOn = crdDefinition
    });

    var ct2 = new CronTab("ct2", new CronTabArgs()
    {
        Metadata = new ObjectMetaArgs
        {
            Name = ct.Metadata.Apply(x => x.Name + "2")
        },
        Spec = new CronTabSpecArgs
        {
            CronSpec = "*/5 * * * *",
            Image = "pierskarsenbarg/hello-world-app"
        }
    }, new CustomResourceOptions()
    {
        DependsOn = crdDefinition
    });
});
