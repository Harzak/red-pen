namespace redpen.demo.desktop.Utils;

/// <summary>
/// An enum value paired with its localized display name.
/// Resource key convention: {EnumTypeName}_{ValueName} (e.g. ETextResponseMode_Concise).
/// </summary>
internal sealed record LocalizedEnumOption<TEnum> where TEnum : struct, Enum
{
    public TEnum Value { get; }
    public string DisplayName { get; }

    public LocalizedEnumOption(TEnum value, ILocalizer localizer)
    {
        ArgumentNullException.ThrowIfNull(localizer);

        this.Value = value;
        this.DisplayName = localizer[$"{typeof(TEnum).Name}_{value}"];
    }

    public static IReadOnlyList<LocalizedEnumOption<TEnum>> CreateAll(ILocalizer localizer)
    {
        ArgumentNullException.ThrowIfNull(localizer);

        return Enum.GetValues<TEnum>()
            .Where(value => Convert.ToInt32(value, CultureInfo.InvariantCulture) != 0)
            .Select(value => new LocalizedEnumOption<TEnum>(value, localizer))
            .ToList();
    }
}