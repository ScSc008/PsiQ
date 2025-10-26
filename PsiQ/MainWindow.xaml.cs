using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PsiQ.Data;    
using PsiQ.Models;  
using System.Linq;

namespace PsiQ
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CarregarAgendamentos();
        }


        private void CarregarAgendamentos()
        {
            using (var context = new Context())
            {

                dgAgendamentos.ItemsSource = context.Agendamentos.ToList();
            }
        }


        private Agendamento _agendamentoSelecionado;

        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new Context())
            {


                if (string.IsNullOrWhiteSpace(txtPaciente.Text) || !dpData.SelectedDate.HasValue || cbHora.SelectedItem == null)
                {
                    MessageBox.Show("Preencha todos os campos!", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using (var Context = new Context())
                {
                    if (_agendamentoSelecionado == null) // Criar
                    {
                        DateTime selectedDate = dpData.SelectedDate.Value;
                        DateOnly data = DateOnly.FromDateTime(dpData.SelectedDate.Value);

                        string horaStr = (cbHora.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "08:00";
                        TimeOnly hora = TimeOnly.Parse(horaStr);

                        var novoAgendamento = new Agendamento
                        {
                            Paciente = txtPaciente.Text,
                            Data = data,
                            Hora = hora
                        };
                        context.Agendamentos.Add(novoAgendamento);
                        MessageBox.Show("Agendamento salvo com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        var agendamentoParaAtualizar = context.Agendamentos.Find(_agendamentoSelecionado.Id);
                        if (agendamentoParaAtualizar != null)
                        {
                            DateTime selectedDate = dpData.SelectedDate.Value;
                            DateOnly data = DateOnly.FromDateTime(dpData.SelectedDate.Value);

                            string horaStr = (cbHora.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "08:00";
                            TimeOnly hora = TimeOnly.Parse(horaStr);

                            agendamentoParaAtualizar.Paciente = txtPaciente.Text;
                            agendamentoParaAtualizar.Hora = hora;
                            agendamentoParaAtualizar.Data = data;
                        }
                        MessageBox.Show("Agendamento atualizado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    context.SaveChanges();
                }
                CarregarAgendamentos();
                LimparFormulario();
            }
        }

        private void LimparFormulario()
        {
            txtPaciente.Clear();
            cbHora.SelectedItem = null;
            dpData.SelectedDate = null;
            _agendamentoSelecionado = null;
            dgAgendamentos.SelectedItem = null;
            btnExcluir.IsEnabled = false;

        }
        private void btnLimpar_Click(object sender, RoutedEventArgs e)
        {
            LimparFormulario();
        }



        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if (_agendamentoSelecionado == null)
            {
                MessageBox.Show("Selecione um agendamento para excluir.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var resultado = MessageBox.Show(
                $"Tem certeza que deseja excluir o agendamento de '{_agendamentoSelecionado.Paciente}'?",
                "Confirmação de Exclusão",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (resultado == MessageBoxResult.Yes)
            {
                using (var context = new Context())
                {
                    var agendamentoParaExcluir = context.Agendamentos.Find(_agendamentoSelecionado.Id);
                    if (agendamentoParaExcluir != null)
                    {
                        context.Agendamentos.Remove(agendamentoParaExcluir);
                        context.SaveChanges();
                    }
                }
                MessageBox.Show("Agendamento excluído com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                CarregarAgendamentos();
                LimparFormulario();
            }

        }

        private void dgAgendamentos_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _agendamentoSelecionado = dgAgendamentos.SelectedItem as Agendamento;
            if (_agendamentoSelecionado != null)
            {
                txtPaciente.Text = _agendamentoSelecionado.Paciente;
                dpData.SelectedDate = _agendamentoSelecionado.Data.ToDateTime(TimeOnly.MinValue);
                cbHora.SelectedItem = _agendamentoSelecionado.Hora.ToString(); 

                btnExcluir.IsEnabled = true;
            }

        }
    }
}