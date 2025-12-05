using BE;
using BL.StateLoop;
using BL.States;
using System.Collections.Generic;

namespace BL
{
    public class ReproductorContext
    {
        public IReproductorState EstadoActual { get; private set; }
        public ILoopState LoopStateActual { get; private set; }

        public List<Cancion> Lista { get; set; }
        public int IndiceActual { get; set; }

        public Cancion CancionActual =>
            Lista != null && Lista.Count > 0 ? Lista[IndiceActual] : null;

        public ReproductorContext(List<Cancion> lista)
        {
            Lista = lista;
            IndiceActual = 0;

            EstadoActual = new StoppedState();
            LoopStateActual = new LoopInactivoState();
        }

        #region Acciones Principales
        public void Play() => EstadoActual.Play(this);

        public void Pause() => EstadoActual.Pause(this);

        public void Stop() => EstadoActual.Stop(this);

        public void Next() => EstadoActual.Next(this);

        public void Previous() => EstadoActual.Previous(this);

        public void ChangeLoopState() => LoopStateActual.ChangeLoopState(this);
        #endregion

        #region Métodos Internos
        public void SetState(IReproductorState nuevoEstado)
        {
            EstadoActual = nuevoEstado;
        }

        public void SetLoopState(ILoopState nuevoLoopState)
        {
            LoopStateActual = nuevoLoopState;
        }

        public void AvanzarCancion()
        {
            LoopStateActual.NextSong(this);
        }

        public void RetrocederCancion()
        {
            LoopStateActual.PreviousSong(this);
        }
        #endregion
    }
}
