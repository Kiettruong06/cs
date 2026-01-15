namespace RiceStoreOOP.Core
{
    /// <summary>
    /// Interface thể hiện khả năng áp dụng giảm giá.
    /// </summary>
    public interface IDiscountable
    {
        decimal GetDiscountAmount(decimal amountBeforeDiscount);
    }
}