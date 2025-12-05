namespace BL
{
    public interface IReproductorState
    {
        void Play(ReproductorContext context);
        void Pause(ReproductorContext context);
        void Stop(ReproductorContext context);
        void Next(ReproductorContext context);
        void Previous(ReproductorContext context);
    }
}
