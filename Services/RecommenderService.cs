using StackExchange.Redis;

public class RecommenderService
{
    private readonly IDatabase _db;
    private const string Key = "product_purchases";

    public RecommenderService(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    // Record which products were bought together
    public async Task RecordPurchaseAsync(List<int> productIds)
    {
        foreach (var productId in productIds)
        {
            foreach (var withProductId in productIds)
            {
                if (productId != withProductId)
                {
                    await _db.SortedSetIncrementAsync(
                        $"{Key}:{productId}",
                        withProductId.ToString(),
                        1
                    );
                }
            }
        }
    }

    // Get top recommended products for a given product
    public async Task<List<int>> GetRecommendationsAsync(int productId, int count = 4)
    {
        var results = await _db.SortedSetRangeByRankWithScoresAsync(
            $"{Key}:{productId}",
            0, count - 1,
            StackExchange.Redis.Order.Descending  // ← исправлено
        );

        return results.Select(r => int.Parse(r.Element.ToString())).ToList();
    }
}