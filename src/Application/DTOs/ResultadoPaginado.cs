public class ResultadoPaginado<T>
{
    public IEnumerable<T> Itens { get; set; } = Enumerable.Empty<T>();
    public int TotalRegistros { get; set; }
}