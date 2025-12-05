namespace BL.States
{
    public class PlayingState : IReproductorState
    {
        public void Play(ReproductorContext context)
        {
            // Ya está reproduciendo
        }

        public void Pause(ReproductorContext context)
        {
            context.SetState(new PausedState());
            // Acá se podría agregar lógica para pausar la reproducción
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
