namespace BL.StateLoop
{
    public interface ILoopState
    {
        void NextSong(ReproductorContext context);
        void PreviousSong(ReproductorContext context);
        void ChangeLoopState(ReproductorContext context);
    }
}
