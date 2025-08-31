namespace TypestateArticle.Interfaces;

public interface ITypeState<out T> where T : class
{
    public T Instance { get; }

    /// <summary>
    ///     Checks whether the current TypeState instance matches the specified state of the instance.
    /// </summary>
    /// <returns></returns>
    bool CheckValidState();
}
