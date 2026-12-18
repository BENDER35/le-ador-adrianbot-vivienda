using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace LeñadorAdrianBot
{
    public partial class MainWindow : Window
    {
        // Diccionarios para multi-idioma
        private Dictionary<string, Dictionary<string, string>> traducciones;
        private string idiomaActual = "es";

        public MainWindow()
        {
            InitializeComponent();
            CargarTraducciones();
            AplicarIdioma();
            CargarTiposCertificado();
            CargarIdentificacion();
            CargarCertificadosDigitales();
        }

        private void CargarTraducciones()
        {
            traducciones = new Dictionary<string, Dictionary<string, string>>
            {
                ["es"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - Gestor de Certificados de Vivienda Energetica",
                    ["tramite_presencial"] = "Certificado Presencial",
                    ["tramite_telematico"] = "Certificado Telemático",
                    ["cita_previa"] = "Cita Previa",
                    ["tramite_directo"] = "Trámite Directo",
                    ["tipo_certificado"] = "Tipo de certificado",
                    ["identificacion"] = "Identificación",
                    ["certificado_digital"] = "Certificado digital",
                    ["solicitar"] = "Solicitar Trámite",
                    ["estado"] = "Estado: ",
                    ["archivo"] = "Archivo",
                    ["salir"] = "Salir",
                    ["trámite"] = "Trámite",
                    ["certificado"] = "Certificado",
                    ["telemático"] = "Telemático",
                    ["digital"] = "Digital",
                    ["camarfirma"] = "Camarfirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "DNI Electrónico",
                    ["clavepin"] = "Clave PIN",
                    ["clavepermanente"] = "Clave Permanente",
                    ["presencial"] = "Presencial",
                    ["tecnologia"] = "Tecnología",
                    ["madrid"] = "Comunidad de Madrid",
                    ["vivienda"] = "Vivienda",
                    ["energia"] = "Energía",
                    ["certificacion"] = "Certificación"
                },
                ["en"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - Energy Efficiency Certificate Manager",
                    ["tramite_presencial"] = "In-person Certificate",
                    ["tramite_telematico"] = "Telematic Certificate",
                    ["cita_previa"] = "Appointment",
                    ["tramite_directo"] = "Direct Procedure",
                    ["tipo_certificado"] = "Certificate Type",
                    ["identificacion"] = "Identification",
                    ["certificado_digital"] = "Digital Certificate",
                    ["solicitar"] = "Request Procedure",
                    ["estado"] = "Status: ",
                    ["archivo"] = "File",
                    ["salir"] = "Exit",
                    ["trámite"] = "Procedure",
                    ["certificado"] = "Certificate",
                    ["telemático"] = "Telematic",
                    ["digital"] = "Digital",
                    ["camarfirma"] = "Camarfirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "eID",
                    ["clavepin"] = "PIN Key",
                    ["clavepermanente"] = "Permanent Key",
                    ["presencial"] = "In-person",
                    ["tecnologia"] = "Technology",
                    ["madrid"] = "Madrid",
                    ["vivienda"] = "Housing",
                    ["energia"] = "Energy",
                    ["certificacion"] = "Certification"
                },
                ["bable"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - Xestor de Certificados de Vivienda Enerxetica",
                    ["tramite_presencial"] = "Certificado Presencial",
                    ["tramite_telematico"] = "Certificado Telemático",
                    ["cita_previa"] = "Cita Previa",
                    ["tramite_directo"] = "Trámite Directo",
                    ["tipo_certificado"] = "Tipu deCertificado",
                    ["identificacion"] = "Identificación",
                    ["certificado_digital"] = "Certificado Digital",
                    ["solicitar"] = "Solicitar Trámite",
                    ["estado"] = "Estado: ",
                    ["archivo"] = "Archivu",
                    ["salir"] = "Salir",
                    ["trámite"] = "Trámite",
                    ["certificado"] = "Certificado",
                    ["telemático"] = "Telemático",
                    ["digital"] = "Digital",
                    ["camarfirma"] = "Camarfirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "DNI Electrónico",
                    ["clavepin"] = "Clave PIN",
                    ["clavepermanente"] = "Clave Permanente",
                    ["presencial"] = "Presencial",
                    ["tecnologia"] = "Tecnoloxía",
                    ["madrid"] = "Comunidad de Madrid",
                    ["vivienda"] = "Vivienda",
                    ["energia"] = "Enerxia",
                    ["certificacion"] = "Certificación"
                },
                ["and"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - Gestor de Certificados de Vivienda Energetica",
                    ["tramite_presencial"] = "Certificado Presencial",
                    ["tramite_telematico"] = "Certificado Telemático",
                    ["cita_previa"] = "Cita Previa",
                    ["tramite_directo"] = "Trámite Directo",
                    ["tipo_certificado"] = "Tipo de certificado",
                    ["identificacion"] = "Identificación",
                    ["certificado_digital"] = "Certificado digital",
                    ["solicitar"] = "Solicitar Trámite",
                    ["estado"] = "Estado: ",
                    ["archivo"] = "Archivo",
                    ["salir"] = "Salir",
                    ["trámite"] = "Trámite",
                    ["certificado"] = "Certificado",
                    ["telemático"] = "Telemático",
                    ["digital"] = "Digital",
                    ["camarfirma"] = "Camarfirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "DNI Electrónico",
                    ["clavepin"] = "Clave PIN",
                    ["clavepermanente"] = "Clave Permanente",
                    ["presencial"] = "Presencial",
                    ["tecnologia"] = "Tecnología",
                    ["madrid"] = "Comunidad de Madrid",
                    ["vivienda"] = "Vivienda",
                    ["energia"] = "Energía",
                    ["certificacion"] = "Certificación"
                },
                ["val"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - Gestor de Certificats de Vivenda Energetica",
                    ["tramite_presencial"] = "Certificat Presencial",
                    ["tramite_telematico"] = "Certificat Telemàtic",
                    ["cita_previa"] = "Cita Previa",
                    ["tramite_directo"] = "Tràmits Directes",
                    ["tipo_certificado"] = "Tipus de certífic",
                    ["identificacion"] = "Identificació",
                    ["certificado_digital"] = "Certificat digital",
                    ["solicitar"] = "Solicitar Tràmits",
                    ["estado"] = "Estat: ",
                    ["archivo"] = "Arxiu",
                    ["salir"] = "Sortir",
                    ["trámite"] = "Tràmits",
                    ["certificado"] = "Certificat",
                    ["telemático"] = "Telemàtic",
                    ["digital"] = "Digital",
                    ["camarfirma"] = "Camarfirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "DNI Electrònic",
                    ["clavepin"] = "Clau PIN",
                    ["clavepermanente"] = "Clau Permanent",
                    ["presencial"] = "Presencial",
                    ["tecnologia"] = "Teologia",
                    ["madrid"] = "Comunitat de Madrid",
                    ["vivienda"] = "Vivenda",
                    ["energia"] = "Energía",
                    ["certificacion"] = "Certificació"
                },
                ["eu"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - Energi Sertifikazapen Gestiona",
                    ["tramite_presencial"] = "Presen Sertifikat",
                    ["tramite_telematico"] = "Telematik Sertifikat",
                    ["cita_previa"] = "Arako Sartu",
                    ["tramite_directo"] = "Lehentasun Dengozko",
                    ["tipo_certificado"] = "Sertifikako Marka",
                    ["identificacion"] = "Identifikazioa",
                    ["certificado_digital"] = "Digital Sertifikat",
                    ["solicitar"] = "Sertifikatu Askotzea",
                    ["estado"] = "Betezen: ",
                    ["archivo"] = "Fitxategia",
                    ["salir"] = "Izesle",
                    ["trámite"] = "Sertifikat",
                    ["certificado"] = "Sertifikat",
                    ["telemático"] = "Telematik",
                    ["digital"] = "Digitala",
                    ["camarfirma"] = "Camarfirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "DIGIN",
                    ["clavepin"] = "PIN Klabu",
                    ["clavepermanente"] = "Permanentts Klabu",
                    ["presencial"] = "Presenarkl",
                    ["tecnologia"] = "Teknologia",
                    ["madrid"] = "Madrid.",
                    ["vivienda"] = "Cas Squared",
                    ["energia"] = "Egunerzia",
                    ["certificacion"] = "Sertifikatzen"
                },
                ["de"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - Energiescheine-Verwalter",
                    ["tramite_presencial"] = "Vor-Ort-Zertifikat",
                    ["tramite_telematico"] = "Telematisches Zertifikat",
                    ["cita_previa"] = "Vorraus Termin",
                    ["tramite_directo"] = "Direktes Verfahren",
                    ["tipo_certifikat"] = "Zertifikattyp",
                    ["identifikationen"] = "Identifizierung",
                    ["certificado_digital"] = "Digitales Zertifikat",
                    ["solicitar"] = "Verfahren anfordern",
                    ["estado"] = "Status: ",
                    ["archivo"] = "Datei",
                    ["salir"] = "Verlassen",
                    ["trámite"] = "Verfahren",
                    ["certificado"] = "Zertifikat",
                    ["telemático"] = "Telematisch",
                    ["digital"] = "Digital",
                    ["camarfirma"] = "Camarfirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "Elektronischer Personalausweis",
                    ["clavepin"] = "PIN-Schlüssel",
                    ["clavepermanente"] = "Dauerhafter Schlüssel",
                    ["presencial"] = "Vor-Ort",
                    ["tecnologia"] = "Technologie",
                    ["madrid"] = "Gemeinde Madrid",
                    ["vivienda"] = "Wohnung",
                    ["energia"] = "Energie",
                    ["certificacion"] = "Zertifizierung"
                },
                ["mar"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - Energi Sertifikazapen Gestiona",
                    ["tramite_presencial"] = "Badwi Sertifikat",
                    ["tramite_telematico"] = "Telebi Sertifikat",
                    ["cita_previa"] = "Miqdar Sartu",
                    ["tramite_directo"] = "Diril Prosedura",
                    ["tipo_certificado"] = "Sertifikat Marka",
                    ["identificacion"] = "Identifikason",
                    ["certificado_digital"] = "Digital Sertifikat",
                    ["solicitar"] = "Sertifikat Askot",
                    ["estado"] = "Hali: ",
                    ["archivo"] = "Fajl",
                    ["salir"] = "Khruj",
                    ["trámite"] = "Sertifikat",
                    ["certificado"] = "Sertifikat",
                    ["telemático"] = "Telebi",
                    ["digital"] = "Digital",
                    ["camarfirma"] = "Camarfirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "DIGIN",
                    ["clavepin"] = "PIN Klabu",
                    ["clavepermanente"] = "Permanent Klabu",
                    ["presencial"] = "Badwi",
                    ["tecnologia"] = "Teknolojia",
                    ["madrid"] = "Madrid",
                    ["vivienda"] = "Vivienda",
                    ["energia"] = "Energia",
                    ["certificacion"] = "Sertifikasyon"
                },
                ["ar"] = new Dictionary<string, string>
                {
                    ["titulo"] = "Leñador Adrian Bot - إدارة شهادات الطاقة السكنية",
                    ["tramite_presencial"] = "شهادة شخصية",
                    ["tramite_telematico"] = "شهادة تيليماتيكية",
                    ["cita_previa"] = "موعد سابق",
                    ["tramite_directo"] = "إجراء مباشر",
                    ["tipo_certificado"] = "نوع الشهادة",
                    ["identificacion"] = "هوية",
                    ["certificado_digital"] = "شهادة رقمية",
                    ["solicitar"] = "طلب إجراء",
                    ["estado"] = "الحالة: ",
                    ["archivo"] = "ملف",
                    ["salir"] = "مغادرة",
                    ["trámite"] = "إجراء",
                    ["certificado"] = "شهادة",
                    ["telemático"] = "تيليماتيكية",
                    ["digital"] = "رقمية",
                    ["camarfirma"] = "كامارفirma",
                    ["fnmt"] = "FNMT",
                    ["dnielectronico"] = "هويةElectronic",
                    ["clavepin"] = "مفتاح PIN",
                    ["clavepermanente"] = "مفتاح دائم",
                    ["presencial"] = "شخصي",
                    ["tecnologia"] = "تكنولوجيا",
                    ["madrid"] = "مجتمع مدريد",
                    ["vivienda"] = "إسكان",
                    ["energia"] = "طاقة",
                    ["certificacion"] = "شهادة"
                }
            };
        }

        private void AplicarIdioma()
        {
            if (traducciones.ContainsKey(idiomaActual))
            {
                var dic = traducciones[idiomaActual];
                if (tbTitulo != null) tbTitulo.Text = dic["titulo"];
                if (miSalir != null) miSalir.Header = dic["salir"];
                if (miTramite != null) miTramite.Header = dic["trámite"];
                if (miCertificadoPresencial != null) miCertificadoPresencial.Header = dic["tramite_presencial"];
                if (miCertificadoTelematico != null) miCertificadoTelematico.Header = dic["tramite_telematico"];
                if (miCitaPrevia != null) miCitaPrevia.Header = dic["cita_previa"];
                if (btnSolicitar != null) btnSolicitar.Content = dic["solicitar"];
                if (tbEstado != null) tbEstado.Text = dic["estado"];
            }
        }

        private void CargarTiposCertificado()
        {
            cmbTipoCertificado.Items.Add("Certificado de Eficiencia Energética");
            cmbTipoCertificado.Items.Add("Certificado de Consumo Energético");
            cmbTipoCertificado.Items.Add("Certificado de Rating Energético");
        }

        private void CargarIdentificacion()
        {
            cmbIdentificacion.Items.Add("DNI Electrónico");
            cmbIdentificacion.Items.Add("Clave PIN");
            cmbIdentificacion.Items.Add("Clave Permanente");
            cmbIdentificacion.Items.Add("Camarfirma");
            cmbIdentificacion.Items.Add("FNMT");
        }

        private void CargarCertificadosDigitales()
        {
            cmbCertificadoDigital.Items.Add("Camarfirma");
            cmbCertificadoDigital.Items.Add("FNMT");
            cmbCertificadoDigital.Items.Add("DNI Electrónico");
            cmbCertificadoDigital.Items.Add("Clave PIN");
            cmbCertificadoDigital.Items.Add("Clave Permanente");
        }

        private void rbTramite_Click(object sender, RoutedEventArgs e)
        {
            // Actualizar estado según la selección
            RadioButton rb = sender as RadioButton;
            if (rb != null)
            {
                tbEstado.Text = "Modo: " + rb.Content.ToString();
            }
        }

        private void cmbTipoCertificado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            tbEstado.Text += "Tipo de certificado seleccionado: " + (cmbTipoCertificado.SelectedItem as ComboBoxItem)?.Content;
        }

        private void cmbIdentificacion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            tbEstado.Text += " | Identificación: " + (cmbIdentificacion.SelectedItem as ComboBoxItem)?.Content;
        }

        private void cmbCertificadoDigital_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            tbEstado.Text += " | Certificado digital: " + (cmbCertificadoDigital.SelectedItem as ComboBoxItem)?.Content;
        }

        private void btnSolicitar_Click(object sender, RoutedEventArgs e)
        {
            string tipo = (cmbTipoCertificado.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            string id = (cmbIdentificacion.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            string certDigital = (cmbCertificadoDigital.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            // Validación básica
            if (string.IsNullOrEmpty(tipo) || tipo == "Seleccione un tipo")
            {
                MessageBox.Show("Por favor, seleccione un tipo de certificado.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Mostrar confirmación
            string mensaje = $"Iniciando trámite para: {tipo}\n";
            mensaje += $"Identificación: {id}\n";
            mensaje += $"Certificado digital: {certDigital}\n";
            mensaje += $"Modo: {(rbPresencial.IsChecked == true ? "Presencial" : "Telemático")}\n";
            mensaje += $"Cita Previa: {(rbCitaPrevia.IsChecked == true ? "Solicitar cita" : "Trámite directo")}";

            MessageBox.Show(mensaje, "Leñador Adrian Bot - Solicitud de Trámite", MessageBoxButton.OK, MessageBoxImage.Information);

            // Aquí iría la lógica real de solicitud
            tbEstado.Text = "Trámite solicitado correctamente.";
        }

        private void miSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void miCertificadoPresencial_Click(object sender, RoutedEventArgs e)
        {
            rbPresencial.IsChecked = true;
            rbTramite_Click(rbPresencial, new RoutedEventArgs());
        }

        private void miCertificadoTelematico_Click(object sender, RoutedEventArgs e)
        {
            rbTelematico.IsChecked = true;
            rbTramite_Click(rbTelematico, new RoutedEventArgs());
        }

        private void miCitaPrevia_Click(object sender, RoutedEventArgs e)
        {
            rbCitaPrevia.IsChecked = true;
            rbTramite_Click(rbCitaPrevia, new RoutedEventArgs());
        }

        private void miCamarfirma_Click(object sender, RoutedEventArgs e)
        {
            cmbCertificadoDigital.SelectedItem = "Camarfirma";
        }

        private void miFNMT_Click(object sender, RoutedEventArgs e)
        {
            cmbCertificadoDigital.SelectedItem = "FNMT";
        }

        private void miDNIElectronico_Click(object sender, RoutedEventArgs e)
        {
            cmbCertificadoDigital.SelectedItem = "DNI Electrónico";
        }

        private void miClavePin_Click(object sender, RoutedEventArgs e)
        {
            cmbCertificadoDigital.SelectedItem = "Clave PIN";
        }

        private void miClavePermanente_Click(object sender, RoutedEventArgs e)
        {
            cmbCertificadoDigital.SelectedItem = "Clave Permanente";
        }

        private void miIdioma_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuItem = sender as MenuItem;
            if (menuItem != null)
            {
                string nuevoIdioma = menuItem.Tag?.ToString();
                if (!string.IsNullOrEmpty(nuevoIdioma) && traducciones.ContainsKey(nuevoIdioma))
                {
                    idiomaActual = nuevoIdioma;
                    AplicarIdioma();
                }
            }
        }
    }
}