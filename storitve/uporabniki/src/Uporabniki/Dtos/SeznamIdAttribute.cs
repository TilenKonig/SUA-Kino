using System.ComponentModel.DataAnnotations;

namespace Uporabniki.Dtos;

public sealed class SeznamIdAttribute()
    : ValidationAttribute($"Navedite od 1 do {PravilaPolj.NajvecjeSteviloId} pozitivnih ID-jev.")
{
    public override bool IsValid(object? value)
    {
        // Manjkajočo vrednost preverja Required
        if (value is null)
            return true;

        return value is int[] { Length: >= 1 and <= PravilaPolj.NajvecjeSteviloId } idji && idji.All(id => id > 0);
    }
}
