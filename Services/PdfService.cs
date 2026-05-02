using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class PdfService
{
    public byte[] GenerateOrderPdf(Order order)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(12));

                // Header
                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("MyShop")
                            .FontSize(24).Bold().FontColor("#ff9900");
                        col.Item().Text("Order Invoice")
                            .FontSize(14).FontColor("#555");
                    });
                    row.ConstantItem(150).Column(col =>
                    {
                        col.Item().Text($"Order #{order.Id}").Bold();
                        col.Item().Text(order.Created.ToString("MMM dd, yyyy"));
                        col.Item().Text(order.Paid ? "PAID" : "PENDING")
                            .FontColor(order.Paid ? "#00aa00" : "#ff6600").Bold();
                    });
                });

                // Content
                page.Content().PaddingVertical(20).Column(col =>
                {
                    // Customer info
                    col.Item().Background("#f3f3f3").Padding(12).Column(info =>
                    {
                        info.Item().Text("Customer Information").Bold().FontSize(13);
                        info.Item().Text($"{order.FirstName} {order.LastName}");
                        info.Item().Text(order.Email);
                        info.Item().Text($"{order.Address}, {order.PostalCode}, {order.City}");
                    });

                    col.Item().PaddingTop(20);

                    // Items table
                    col.Item().Text("Order Items").Bold().FontSize(13);
                    col.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        // Table header
                        table.Header(header =>
                        {
                            header.Cell().Background("#131921").Padding(6)
                                .Text("Product").FontColor("#ffffff").Bold();
                            header.Cell().Background("#131921").Padding(6)
                                .Text("Qty").FontColor("#ffffff").Bold();
                            header.Cell().Background("#131921").Padding(6)
                                .Text("Price").FontColor("#ffffff").Bold();
                            header.Cell().Background("#131921").Padding(6)
                                .Text("Total").FontColor("#ffffff").Bold();
                        });

                        // Table rows
                        foreach (var item in order.Items)
                        {
                            table.Cell().BorderBottom(1).BorderColor("#eee").Padding(6)
                                .Text(item.Product.Name);
                            table.Cell().BorderBottom(1).BorderColor("#eee").Padding(6)
                                .Text(item.Quantity.ToString());
                            table.Cell().BorderBottom(1).BorderColor("#eee").Padding(6)
                                .Text($"${item.Price}");
                            table.Cell().BorderBottom(1).BorderColor("#eee").Padding(6)
                                .Text($"${item.GetCost()}");
                        }
                    });

                    col.Item().PaddingTop(16).AlignRight().Column(totals =>
                    {
                        totals.Item().Text($"Subtotal: ${order.GetTotalCostBeforeDiscount()}");
                        if (order.Discount > 0)
                        {
                            totals.Item().Text($"Discount ({order.Discount}%): -${order.GetDiscount()}")
                                .FontColor("#b12704");
                        }
                        totals.Item().Text($"Total: ${order.GetTotalCost()}")
                            .Bold().FontSize(14);
                    });
                });

                // Footer
                page.Footer().AlignCenter()
                    .Text($"Thank you for your order! — MyShop © {DateTime.Now.Year}")
                    .FontSize(10).FontColor("#aaa");
            });
        }).GeneratePdf();
    }
}