using System.ComponentModel.DataAnnotations;
using System.Text;
using AirportTicketBookingSystem.Application.Interfaces;

namespace AirportTicketBookingSystem.Application.Classes;

public class MetadataService : IMetadataService
{
    public Dictionary<string, string> GetValidationRules<T>()
    {
        var rules = new Dictionary<string, string>();
        var properties = typeof(T).GetProperties();
        foreach (var property in properties)
        {
            var propertyType = property.PropertyType.Name;
            StringBuilder constrains = new StringBuilder();
            var attributes = property.GetCustomAttributes(true);
            foreach (var attribute in attributes)
            {
                switch (attribute)
                {
                    case RequiredAttribute:
                        constrains.Append("[Required], ");
                        break;
                    case RangeAttribute range:
                        constrains.Append($"[The allowed range {range.Minimum} to {range.Maximum}], ");
                        break;
                    case ValidationAttribute customAttr when customAttr.GetType().Name == "FutureDate":
                        constrains.Append("Allowed Range (today -> future), ");
                        break;
                }
            }

            string finalRuleText = $"Type: {propertyType} | Constraints: {constrains.ToString()}";

            rules.Add(property.Name, finalRuleText);
        }

        return rules;
    }
}