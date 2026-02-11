using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ShadcnUI.Wpf
{
    /// <summary>
    /// Button控件的附加属性帮助类
    /// 提供Button控件缺少的属性，如圆角、变体等
    /// </summary>
    public static class ButtonHelper
    {
        #region Variant 变体样式属性
        
        /// <summary>
        /// Button变体样式属性
        /// </summary>
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.RegisterAttached(
                "Variant",
                typeof(ButtonVariant),
                typeof(ButtonHelper),
                new PropertyMetadata(ButtonVariant.Default));

        public static ButtonVariant GetVariant(DependencyObject element)
        {
            return (ButtonVariant)element.GetValue(VariantProperty);
        }

        public static void SetVariant(DependencyObject element, ButtonVariant value)
        {
            element.SetValue(VariantProperty, value);
        }

        #endregion

        #region Size 大小属性

        /// <summary>
        /// Button大小属性
        /// </summary>
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.RegisterAttached(
                "Size",
                typeof(ButtonSize),
                typeof(ButtonHelper),
                new PropertyMetadata(ButtonSize.Default));

        public static ButtonSize GetSize(DependencyObject element)
        {
            return (ButtonSize)element.GetValue(SizeProperty);
        }

        public static void SetSize(DependencyObject element, ButtonSize value)
        {
            element.SetValue(SizeProperty, value);
        }

        #endregion

        #region Radius 圆角属性

        /// <summary>
        /// Button圆角半径属性
        /// </summary>
        public static readonly DependencyProperty RadiusProperty =
            DependencyProperty.RegisterAttached(
                "Radius",
                typeof(double),
                typeof(ButtonHelper),
                new PropertyMetadata(6.0));

        public static double GetRadius(DependencyObject element)
        {
            return (double)element.GetValue(RadiusProperty);
        }

        public static void SetRadius(DependencyObject element, double value)
        {
            element.SetValue(RadiusProperty, value);
        }

        #endregion

        #region Icon 图标属性

        /// <summary>
        /// Button图标属性
        /// </summary>
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.RegisterAttached(
                "Icon",
                typeof(object),
                typeof(ButtonHelper),
                new PropertyMetadata(null));

        public static object GetIcon(DependencyObject element)
        {
            return element.GetValue(IconProperty);
        }

        public static void SetIcon(DependencyObject element, object value)
        {
            element.SetValue(IconProperty, value);
        }

        #endregion

        #region IconPlacement 图标位置属性

        /// <summary>
        /// Button图标位置属性
        /// </summary>
        public static readonly DependencyProperty IconPlacementProperty =
            DependencyProperty.RegisterAttached(
                "IconPlacement",
                typeof(IconPlacement),
                typeof(ButtonHelper),
                new PropertyMetadata(IconPlacement.Left));

        public static IconPlacement GetIconPlacement(DependencyObject element)
        {
            return (IconPlacement)element.GetValue(IconPlacementProperty);
        }

        public static void SetIconPlacement(DependencyObject element, IconPlacement value)
        {
            element.SetValue(IconPlacementProperty, value);
        }

        #endregion

        #region Loading 加载状态属性

        /// <summary>
        /// Button加载状态属性
        /// </summary>
        public static readonly DependencyProperty IsLoadingProperty =
            DependencyProperty.RegisterAttached(
                "IsLoading",
                typeof(bool),
                typeof(ButtonHelper),
                new PropertyMetadata(false));

        public static bool GetIsLoading(DependencyObject element)
        {
            return (bool)element.GetValue(IsLoadingProperty);
        }

        public static void SetIsLoading(DependencyObject element, bool value)
        {
            element.SetValue(IsLoadingProperty, value);
        }

        #endregion
    }

    /// <summary>
    /// Button变体样式枚举
    /// </summary>
    public enum ButtonVariant
    {
        Default,
        Destructive,
        Outline,
        Secondary,
        Ghost,
        Link
    }

    /// <summary>
    /// Button大小枚举
    /// </summary>
    public enum ButtonSize
    {
        Default,
        Sm,
        Lg,
        Icon
    }

    /// <summary>
    /// 图标位置枚举
    /// </summary>
    public enum IconPlacement
    {
        Left,
        Right
    }
}