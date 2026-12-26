public class ExpiryTests
{
    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    public void DeadlineIsExclusive(int ticks, bool available)
    {
        var end = DateTime.UtcNow;
        Assert.Equal(available, Domain.Entities.Reservation.Available(end, end.AddTicks(ticks)));
    }
}