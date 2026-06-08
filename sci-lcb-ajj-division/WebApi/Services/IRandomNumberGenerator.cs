namespace WebApi.Services
{
    public interface IRandomNumberGenerator
    {
        int Next(int minValue, int maxValue);
    }

    public class RandomNumberGenerator : IRandomNumberGenerator
    {
        private Random _random = new Random();

        public int Next(int minValue, int maxValue)
        {
            return _random.Next(minValue, maxValue);
        }
    }
}
