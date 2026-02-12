using backend.Data.DTOs.Preference;
using backend.Models;

namespace backend.Data.Mappers;
public static class PreferenceDtoMappers
{
    public static PreferenceReadDto ToPreferenceReadDto(this Preference m){
        return new PreferenceReadDto{
            Label = m.Label,
            Value = m.Value
        };
    }
}
