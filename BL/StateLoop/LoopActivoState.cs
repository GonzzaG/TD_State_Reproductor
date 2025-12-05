namespace BL.StateLoop
{
    public class LoopActivoState : ILoopState
    {
        public void ChangeLoopState(ReproductorContext context)
        {
            // Cambia al estado inactivo
            context.SetLoopState(new LoopInactivoState());
        }

        public void NextSong(ReproductorContext context)
        {
            // No hace nada, mantiene la misma canción
        }

        public void PreviousSong(ReproductorContext context)
        {
            // Igual, mantiene la misma canción
            context.EstadoActual.Play(context);
        }
    }
}
