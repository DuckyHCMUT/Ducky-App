using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace DuckyApp.Dtos.Validation;

// リストの中に null があれば、400 にする
public class NoNullItemsAttribute() : ValidationAttribute("{0} に null は入れられません。")
{
    public override bool IsValid(object? value)
    {
        if (value is IEnumerable items)
        {
            foreach (var item in items)
            {
                if (item is null)
                {
                    return false;
                }
            }
        }

        return true;
    }
}