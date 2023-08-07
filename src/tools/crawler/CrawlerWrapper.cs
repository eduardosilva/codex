using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Codex.Tools.Crawler;
/// <summary>
/// Provides utility methods for extracting values from HTML content using crawler attributes.
/// </summary>
public static class CrawlerWrapper
{
    /// <summary>
    /// Fills the properties of the specified instance with values extracted from the HTML content using crawler attributes.
    /// </summary>
    /// <typeparam name="T">The type of the instance to fill.</typeparam>
    /// <param name="instance">The instance to fill with extracted values.</param>
    /// <param name="content">The HTML content to extract values from.</param>
    /// <remarks>
    /// This method iterates through the properties of the specified instance and extracts values based on the provided
    /// <see cref="CrawlerAttribute"/> applied to the properties.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="instance"/> is <c>null</c>.</exception>
    /// <example>
    /// <code>
    /// var productResponse = new ProductResponse();
    /// var htmlContent = "<header><title>Product Title</title></header>";
    /// CrawlerWrapper.Fill(productResponse, htmlContent);
    /// Console.WriteLine(productResponse.Title); // Output: Product Title
    /// </code>
    /// </example>
    public static void Fill<T>(T instance, string content)
        where T : class
    {
        var properties = typeof(T).GetProperties();

        foreach (var property in properties)
        {
            var attributes = property.GetCustomAttributes<CrawlerAttribute>();

            foreach (var attribute in attributes)
            {
                var matches = Regex.Match(content, attribute.Pattern, RegexOptions.None, TimeSpan.FromSeconds(2));
                if (matches.Groups.Count == 0) continue;

                var value = matches.Groups[attribute.Index].Value;
                if (string.IsNullOrEmpty(value)) continue;

                var converter = TypeDescriptor.GetConverter(property.PropertyType);

                if (!string.IsNullOrEmpty(attribute.CultureName))
                {
                    property.SetValue(instance, converter.ConvertFromString(null, CultureInfo.CreateSpecificCulture(attribute.CultureName), value));
                    break;
                }

                property.SetValue(instance, converter.ConvertFromString(value));
                break;
            }
        }
    }
}
