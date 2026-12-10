using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static Mono.Security.X509.X520;

namespace SoD_UIExpansionLibrary
{
    internal static class Extensions
    {
        internal static T TryFind<T>(this UnityEngine.Object Parent, string Path) where T : Component
        {
            if (Parent == null) return null;
            Transform ParentTransform;

            if (Parent is GameObject gameObject) ParentTransform = gameObject.transform;
            else if (Parent is Component component) ParentTransform = component.transform;
            else return null;

            Transform Child = ParentTransform.Find(Path);
            return Child != null ? Child.GetComponent<T>() : null;
        }

        internal static string RemoveWhitespace(this string TextContents) => string.Concat(TextContents.Where(c => !char.IsWhiteSpace(c)));
    }
}
