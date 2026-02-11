# 要求

- 这是一个wpf的开源项目，所有的代码规范请按照开源项目的来
- `ShadcnUI.Wpf`是控件库，实现https://ui.shadcn.com/的样式，将所有能设置的属性开放出来。
- `ShadcnUI.Wpf.Colors`用于对每个控件调色，来1:1还原https://ui.shadcn.com/的控件样式
- `ShadcnUI.Wpf.Sample`是所有控件的呈现样例，最好与官网的样例保持一致，实现1:1还原
- 对于wpf控件的开发，建立每个控件的独立的Helper,使用附加属性来弥补button没有的属性，例如button没有cordius,则在Button中添加ButtonHelper.Cordius附加属性，其他控件以此类推，最后达到通过各种设置button本来的属性和附件属性，能够达到https://ui.shadcn.com/的button的各种状态和效果

