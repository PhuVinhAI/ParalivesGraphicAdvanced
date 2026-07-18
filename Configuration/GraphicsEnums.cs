namespace ParalivesGraphicAdvanced.Configuration
{
    public enum GraphicsPreset
    {
        Custom,
        Performance,
        Balanced,
        High,
        Ultra,
        Cinematic,
        GameDefault
    }

    public enum ShadowCascadeMode
    {
        Disabled = 0,
        TwoCascades = 2,
        FourCascades = 4
    }

    public enum AntiAliasingMode
    {
        Disabled = 0,
        MSAA2x = 2,
        MSAA4x = 4,
        MSAA8x = 8
    }

    public enum ShadowMapSize
    {
        Size256 = 256,
        Size512 = 512,
        Size1024 = 1024,
        Size2048 = 2048,
        Size4096 = 4096,
        Size8192 = 8192
    }

    public enum EffectOverride
    {
        KeepGameSetting,
        ForceEnabled,
        ForceDisabled
    }
}
