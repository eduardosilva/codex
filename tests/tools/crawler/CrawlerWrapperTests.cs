using Codex.Services.Responses;
using Codex.Tools.Crawler;
namespace Codex.Tests.Tools.Crawler;
public class CrawlerWrapperTests
{
    [Fact]
    public void Fill_ShouldGetPriceFromDecimalTypeHtmlContent()
    {
        // Arrange
        var a = new ProductResponse();
        var content = "<header><meta property=\"product:price:amount\" content=\"7.99\"/></header>";

        // Act
        CrawlerWrapper.Fill(a, content);

        // Assert
        Assert.Equal(7.99M, a.Price);
    }

    [Fact]
    public void Fill_ShouldGetPriceFromJsonScript()
    {
        // Arrange
        var a = new ProductResponse();
        var content = @"<script data-name=""occ-structured-data"" type=""application/ld+json""> [{""@context"":""https://schema.org/"",""name"":""Refrigerante Coca Cola Original 2L"",""price"":7.99,""priceCurrency"":""BRL""}}] </script>";

        // Act
        CrawlerWrapper.Fill(a, content);

        // Assert
        Assert.Equal(7.99M, a.Price);
    }

    [Fact]
    public void Fill_ShouldGetPriceFromJson()
    {
        // Arrange
        var a = new ProductResponse();
        var content = @"""price"":{""paymentMethodDescription"":""no Pix"",""price"":""29.90"",""fullPrice"":""29.90"",""bestPrice"":""29.90"",""discount"":""0.00"",""__typename"":""Price""}";

        // Act
        CrawlerWrapper.Fill(a, content);

        // Assert
        Assert.Equal(29.90M, a.Price);
    }


    [Fact]
    public void FillA_WithValidPriceContent_ParsesPriceSuccessfully()
    {
        // Arrange
        var a = new ProductResponse();
        var content = @"
        <div class=""a-section aok-hidden twister-plus-buying-options-price-data"">{
            ""desktop_buybox_group_1"":[
                {
                    ""displayPrice"":""R$ 32,90"",
                    ""priceAmount"":32.90,
                    ""currencySymbol"":""R$"",
                    ""integerValue"":""32"",
                    ""decimalSeparator"":"",
                    ""fractionalValue"":""90"",
                    ""symbolPosition"":""left"",
                    ""hasSpace"":true,
                    ""showFractionalPartIfEmpty"":true,
                    ""offerListingId"":""5dvgWH%2FUzFdmvwUhm2jvRUYeGc0Q1ykMxH86dCpH5PrVv6S2JjsPn%2B%2FrosVrHhnMmWDhbyobFYnJ5NXG6xNCu0k%2F2UBavh8ciOeClifctUnFoE9c08ArURbYZLg5IDy70JE4gPOo1hBHDO4CkYKxIM7JGhEIpObtGQTraehsDIsPMt3pvkiwyo7u%2FJvczFK4"",
                    ""locale"":""pt-BR"",
                    ""buyingOptionType"":""NEW"",
                    ""aapiBuyingOptionIndex"":0
                }
            ]
        }</div>
        <div id=""twister-plus-feature"" class=""a-section a-spacing-large aok-hidden"">
            <h3 class=""a-spacing-small a-spacing-top-large twister-plus-header"">Opções de compra e produtos complementares</h3>
            <hr aria-hidden=""true"" class=""a-spacing-small a-divider-normal twister-plus-divider""/>
            <div id=""tp-cc-cards-refresh-strings"" data-multiple-card-invalid-or-selection-invalid-message=""As melhorias escolhidas não estão disponíveis para este vendedor"" data-multiple-details-update-or-cards-refresh-message=""Os melhorias que você escolheu foram atualizadas"" data-single-card-invalid-message=""###cardName não disponível para esta opção"" data-single-details-update-message=""###cardName que você escolheu foi atualizado"" data-single-selection-invalid-message=""###cardName que você escolheu não está disponível para esta opção"" class=""a-section aok-hidden""></div>
            <div id=""tp-cc-cards-refresh-red-notification"" class=""a-section aok-hidden"">
                <div class=""a-box a-alert-inline a-alert-inline-error"" role=""alert"">
                    <div class=""a-box-inner a-alert-container""><i class=""a-icon a-icon-alert""></i><div class=""a-alert-content""></div></div>
                </div>
            </div>
            <div id=""tp-cc-cards-refresh-green-notification"" class=""a-section aok-hidden"">
                <div class=""a-box a-alert-inline a-alert-inline-info"" aria-live=""polite"" aria-atomic=""true"">
                    <div class=""a-box-inner a-alert-container""><i class=""a-icon a-icon-alert""></i><div class=""a-alert-content""></div></div>
                </div>
            </div>
            <input type=""hidden"" id=""twister-plus-active-cards"" value="""" />
            <input type=""checkbox"" id=""twister-plus-checkbox"" class=""aok-hidden"" />
        </div>";

        // Act
        CrawlerWrapper.Fill(a, content);

        // Assert
        Assert.Equal(32.90M, a.Price);
    }
}