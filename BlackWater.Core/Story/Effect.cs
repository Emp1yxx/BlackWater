namespace BlackWater.Core.Story;
// Эффект, который применяется к состоянию игры после выбора

public class Effect
{
    public string Value { get; set; }
    public EffectType Type { get; set; }

    public Effect()
    {
        
    }

    public Effect( string value, EffectType type )
    {
        Value = value;
        Type = type;
    }
}

