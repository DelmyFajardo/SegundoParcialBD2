using TallerMecanico.Web.Models;
namespace TallerMecanico.Models
{
    public class ErrorViewModel
    {
        // El ID único de la solicitud para rastrear el error en los logs
        public string? RequestId { get; set; }

        // Indica si el ID debe mostrarse en la pantalla del usuario
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}