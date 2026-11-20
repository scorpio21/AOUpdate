# Iconos de AOUpdate

Los seis PNG se han incrustado como datos binarios en `Properties/Resources.resx`.
Ya no hacen falta los PNG externos para compilar. No hay `ResXFileRef` para estos seis recursos.

Recursos gráficos (Bitmap): `IconoAplicacionAO`, `IconoCommitPush`, `IconoGestionEtiquetasAsignados`, `IconoSelectorIssues`, `IconoComentariosIssue` e `IconoAuditoriaGit`.

Recursos Icon (embebidos): `IconoPrincipalVentana`, `IconoCommitPushVentana`, `IconoGestionIssuesVentana`, `IconoSelectorIssuesVentana`, `IconoComentariosIssueVentana` e `IconoAuditoriaGitVentana`.

`AOUpdate.csproj` y `installer.iss` utilizan `img/img_frm/aoupdate.ico` como icono principal del EXE e instalador.
Los formularios principales reciben su `Icon` desde `Properties.Resources`.

## Ejemplo

```csharp
Icon = Properties.Resources.IconoAuditoriaGitVentana;
// En controles:
pictureBox1.Image = Properties.Resources.IconoAuditoriaGit;
```

Al incorporar nuevos iconos, recuerda actualizar Resources.resx y regenerar las propiedades en Visual Studio si editas los recursos desde el diseñador.
