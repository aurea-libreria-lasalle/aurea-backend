namespace AureaApi.Services;

// Regla de envío del documento de arquitectura; la usan CarritoService y PedidoService
// para que el carrito y el pedido siempre calculen lo mismo
public static class CalculoEnvio
{
    public const decimal Costo = 99m;
    public const decimal MinimoEnvioGratis = 999m;

    // $99 si el subtotal es menor a $999; gratis desde $999; carrito vacío = 0
    public static decimal Calcular(decimal subtotal)
    {
        if(subtotal <= 0)
            return 0m;

        return subtotal < MinimoEnvioGratis ? Costo : 0m;
    }
}
