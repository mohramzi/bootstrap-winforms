using System;
using System.Collections.Generic;
using System.Text;

namespace Bootstrap
{
    public enum BootstrapInputIconType
    {
        None,
        Search,
        User,
        Mail,
        Lock,
        PasswordEye
    }

    public enum BootstrapValidationState
    {
        None,
        Valid,
        Invalid
    }

    public enum BootstrapIconPosition
    {
        Left,
        Right
    }
    public enum BootstrapVariant
    {
        Primary,
        Secondary,
        Success,
        Danger,
        Warning,
        Info,
        Light,
        Dark,
        Link,
        Custom
    }

    public enum BootstrapSize
    {
        Small,   // btn-sm / form-control-sm
        Default, // standar
        Large    // btn-lg / form-control-lg
    }
}
