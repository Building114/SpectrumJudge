using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using SpectrumJudge.Core;
using UnityEngine;


namespace SpectrumJudge
{
    internal sealed partial class HitTextVisualWriter
    {
        private VisualState FindState(object instance)
        {
            for (int i = _states.Count - 1; i >= 0; i--)
            {
                VisualState state = _states[i];
                if (state != null && ReferenceEquals(state.Instance, instance))
                    return state;
            }
            return null;
        }

        private void RemoveState(object instance)
        {
            for (int i = _states.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_states[i].Instance, instance))
                    _states.RemoveAt(i);
            }
        }

        private object ResolveMainText(object instance)
        {
            Type type = instance.GetType();
            MemberInfo member;
            if (!_mainTextCache.TryGetValue(type, out member))
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                member = (MemberInfo)type.GetField("mainText", flags) ?? type.GetProperty("mainText", flags);

                if (member == null)
                {
                    FieldInfo[] fields = type.GetFields(flags);
                    for (int i = 0; i < fields.Length; i++)
                    {
                        if (!LooksLikeTextObject(fields[i].FieldType))
                            continue;
                        member = fields[i];
                        break;
                    }
                }
                _mainTextCache[type] = member;
            }

            FieldInfo field = member as FieldInfo;
            if (field != null)
                return field.GetValue(instance);

            PropertyInfo property = member as PropertyInfo;
            if (property != null && property.GetIndexParameters().Length == 0)
                return property.GetValue(instance, null);

            return null;
        }

        private static bool LooksLikeTextObject(Type type)
        {
            if (type == null)
                return false;

            PropertyInfo text = type.GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
            PropertyInfo color = type.GetProperty("color", BindingFlags.Instance | BindingFlags.Public);
            return text != null && text.PropertyType == typeof(string) && color != null;
        }

        private PropertyInfo GetTextProperty(Type type)
        {
            PropertyInfo value;
            if (!_textPropertyCache.TryGetValue(type, out value))
            {
                value = type.GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
                _textPropertyCache[type] = value;
            }
            return value;
        }

        private PropertyInfo GetColorProperty(Type type)
        {
            PropertyInfo value;
            if (!_colorPropertyCache.TryGetValue(type, out value))
            {
                value = type.GetProperty("color", BindingFlags.Instance | BindingFlags.Public);
                _colorPropertyCache[type] = value;
            }
            return value;
        }

        private static bool ColorsClose(Color left, Color right)
        {
            const float tolerance = 0.002f;
            return Math.Abs(left.r - right.r) <= tolerance &&
                Math.Abs(left.g - right.g) <= tolerance &&
                Math.Abs(left.b - right.b) <= tolerance &&
                Math.Abs(left.a - right.a) <= tolerance;
        }

        private void Log(string message)
        {
            if (_log != null)
                _log(message);
        }
    }
}
