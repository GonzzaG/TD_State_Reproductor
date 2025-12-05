namespace BL.States
{
    public class StoppedState : IReproductorState
    {
        public void Play(ReproductorContext context)
        {
            // Cuando está detenido y se presiona Play,
            // cambia el estado a PlayingState.
            // La UI deberá detectar este cambio y llamar al MediaPlayer.Play()

            context.SetState(new PlayingState());
        }

        public void Pause(ReproductorContext context)
        {
            // No cambia el estado
        }

        public void Stop(ReproductorContext context)
        {
            // Ya está detenido, no hacer nada.
        }

        public void Next(ReproductorContext context)
        {
            // STOP + Next -> cambiar canción, pero permanecer detenido
            context.AvanzarCancion();

            // Estado no cambia
        }

        public void Previous(ReproductorContext context)
        {
            // STOP + Previous -> cambiar canción, pero permanecer detenido
            context.RetrocederCancion();

            // Estado no cambia
        }
    }
}
