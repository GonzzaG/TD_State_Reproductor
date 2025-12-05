using BL.States;

namespace BL.StateLoop
{
    public class LoopInactivoState : ILoopState
    {
        public void NextSong(ReproductorContext context)
        {
            if (context.Lista.Count == 0) return;

            context.IndiceActual++;
            if (context.IndiceActual >= context.Lista.Count)
                context.IndiceActual = 0;
        }

        public void PreviousSong(ReproductorContext context)
        {
            context.IndiceActual--;
            if (context.IndiceActual < 0)
            {
                context.IndiceActual = context.Lista.Count - 1; // va a la última
            }
            context.EstadoActual.Play(context); // reproduce la anterior
        }

        public void ChangeLoopState(ReproductorContext context)
        {
            context.SetLoopState(new LoopActivoState());
        }
    }
}
