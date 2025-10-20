namespace ASP_HW15.Services
{
    public class RandomNumberService : IRandomNumberService
    {
        private readonly Random _random = new Random();

        public int GetRandomNumber() => _random.Next(1, 101);
    }
}
