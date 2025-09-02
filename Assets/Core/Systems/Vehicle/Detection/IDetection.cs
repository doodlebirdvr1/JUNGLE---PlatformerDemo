
namespace Interactions
{
    public interface IDetection<T> where T : class, IDetectable
    {
        public bool TryDetectTarget(out T target);
    }


}