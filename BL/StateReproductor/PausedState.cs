namespace BL.States
{
    internal class PausedState : IReproductorState
    {
        public void Play(ReproductorContext context)
        {
            context.SetState(new PlayingState());
        }

        public void Pause(ReproductorContext context)
        {
            // No hace nada ya que es el estado actual
        }

        public void Stop(ReproductorContext context)
        {
            context.SetState(new StoppedState());
        }

        public void Next(ReproductorContext context)
        {
            context.AvanzarCancion();
        }

        public void Previous(ReproductorContext context)
        {
            context.RetrocederCancion();
        }
    }
}
