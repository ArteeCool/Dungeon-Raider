namespace Networking
{
    public interface IInputPropagator
    {
        void PropagateInput(ref NetworkInputData data);
    }
}