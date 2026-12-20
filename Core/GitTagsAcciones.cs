namespace AOUpdate.Core
{
    // Qué botones de la ventana de Git Tags están disponibles; independiente de WinForms.
    internal static class GitTagsAcciones
    {
        internal readonly record struct Estado(bool Crear, bool Actualizar, bool Publicar, bool Checkout, bool Eliminar);

        // Con una operación Git en curso todo queda bloqueado; sin ella, las acciones sobre un
        // tag exigen una selección única y «Publicar» además que el tag no esté ya en origin.
        internal static Estado Calcular(bool operacionEnCurso, bool hayTagSeleccionado, bool publicadoEnOrigin)
        {
            if (operacionEnCurso) return default;
            return new Estado(true, true, hayTagSeleccionado && !publicadoEnOrigin, hayTagSeleccionado, hayTagSeleccionado);
        }
    }
}
