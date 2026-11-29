using Ovoshnig.Mediation;
using Ovoshnig.UI.Basic;
using System;

namespace Ovoshnig.Editor.Mediation;

public static class MediatorCodeTemplate
{
    public static string Create(MediatorType type, string mediatorName, string dependencyA,
        string dependencyB)
    {
        return type switch
        {
            MediatorType.Standard => GenerateStandard(mediatorName, dependencyA, dependencyB),
            MediatorType.UIView => GenerateUIView(mediatorName, dependencyA, dependencyB),
            MediatorType.UIViews => GenerateUIViews(mediatorName, dependencyA, dependencyB),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    private static string GenerateStandard(string mediatorName, string dependencyA, string dependencyB)
    {
        string paramA = GetParamName(dependencyA);
        string paramB = GetParamName(dependencyB);
        string fieldA = GetPrivateFieldName(dependencyA);
        string fieldB = GetPrivateFieldName(dependencyB);

        return
            $$"""
            using {{typeof(Mediator).Namespace}};
            using R3;

            namespace ;

            public class {{mediatorName}}({{dependencyA}} {{paramA}}, {{dependencyB}} {{paramB}})
                : {{nameof(Mediator)}}
            {
                private readonly {{dependencyA}} {{fieldA}} = {{paramA}};
                private readonly {{dependencyB}} {{fieldB}} = {{paramB}};

                protected override void Bind(CompositeDisposable disposables)
                {
                    throw new System.NotImplementedException();
                }
            }

            """;
    }

    private static string GenerateUIView(string mediatorName, string dependencyA, string dependencyB)
    {
        string serviceParam = GetParamName(dependencyA);
        string serviceField = GetPrivateFieldName(dependencyA);

        return
            $$"""
            using {{typeof(UIViewMediator<>).Namespace}};
            using R3;

            namespace ;

            public class {{mediatorName}}({{dependencyA}} {{serviceParam}}, {{dependencyB}} view)
                : {{nameof(UIViewMediator<>)}}<{{dependencyB}}>(view)
            {
                private readonly {{dependencyA}} {{serviceField}} = {{serviceParam}};

                protected override void OnViewEnabled({{dependencyB}} view,
                    CompositeDisposable viewDisposables)
                {
                    throw new System.NotImplementedException();
                }
            }

            """;
    }

    private static string GenerateUIViews(string mediatorName, string dependencyA, string dependencyB)
    {
        string serviceParam = GetParamName(dependencyA);
        string serviceField = GetPrivateFieldName(dependencyA);

        return
            $$"""
            using {{typeof(UIViewsMediator<>).Namespace}};
            using R3;
            using System.Collections.Generic;

            namespace ;

            public class {{mediatorName}}({{dependencyA}} {{serviceParam}},
                IReadOnlyList<{{dependencyB}}> views) : {{nameof(UIViewsMediator<>)}}<{{dependencyB}}>(views)
            {
                private readonly {{dependencyA}} {{serviceField}} = {{serviceParam}};

                protected override void OnViewEnabled({{dependencyB}} view,
                    CompositeDisposable viewDisposables)
                {
                    throw new System.NotImplementedException();
                }
            }

            """;
    }

    private static string GetPrivateFieldName(string typeName) => ToCamelCase(typeName, "_");

    private static string GetParamName(string typeName) => ToCamelCase(typeName);

    private static string ToCamelCase(string typeName, string prefix = "") =>
        string.IsNullOrEmpty(typeName)
            ? string.Empty
            : prefix + char.ToLowerInvariant(typeName[0]) + typeName[1..];
}
