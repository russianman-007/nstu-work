using System;
using System.Windows.Forms;
using System.Drawing;
using ConstructionManagementSystem.Repositories;
using ConstructionManagementSystem.Models;

namespace ConstructionManagementSystem.Forms
{
    // Главное окно приложения
    public partial class MainForm : Form
    {
        private IConstructionRepository repository;
        private TabControl mainTabControl;
        private Dictionary<TabPage, Form> tabForms = new Dictionary<TabPage, Form>();

        public MainForm()
        {
            repository = new ConstructionRepository();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Система управления строительной организацией";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Icon = SystemIcons.Application;

            mainTabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };

            var departmentsTab = new TabPage("Строительные управления");
            var sitesTab = new TabPage("Участки");
            var objectsTab = new TabPage("Объекты");
            var personnelTab = new TabPage("Сотрудники");
            var brigadesTab = new TabPage("Бригады");
            var equipmentTab = new TabPage("Техника");
            var schedulesTab = new TabPage("Графики работ");
            var estimatesTab = new TabPage("Сметы");
            var reportsTab = new TabPage("Отчеты");

            mainTabControl.TabPages.Add(departmentsTab);
            mainTabControl.TabPages.Add(sitesTab);
            mainTabControl.TabPages.Add(objectsTab);
            mainTabControl.TabPages.Add(personnelTab);
            mainTabControl.TabPages.Add(brigadesTab);
            mainTabControl.TabPages.Add(equipmentTab);
            mainTabControl.TabPages.Add(schedulesTab);
            mainTabControl.TabPages.Add(estimatesTab);
            mainTabControl.TabPages.Add(reportsTab);

            SetupDepartmentsTab(departmentsTab);
            SetupSitesTab(sitesTab);
            SetupObjectsTab(objectsTab);
            SetupPersonnelTab(personnelTab);
            SetupBrigadesTab(brigadesTab);
            SetupEquipmentTab(equipmentTab);
            SetupSchedulesTab(schedulesTab);
            SetupEstimatesTab(estimatesTab);
            SetupReportsTab(reportsTab);

            this.Controls.Add(mainTabControl);
            mainTabControl.SelectedIndexChanged += (s, e) =>
            {
                var selectedTab = mainTabControl.SelectedTab;
                if (selectedTab?.Controls.Count > 0 && selectedTab.Controls[0] is Form childForm)
                {
                    var loadMethod = childForm.GetType().GetMethod("LoadData",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Public);
                    loadMethod?.Invoke(childForm, null);
                }
            };
            this.ResumeLayout(false);
        }

        // Вкладка строительных управлений
        private void SetupDepartmentsTab(TabPage tabPage)
        {
            var departmentsForm = new DepartmentsManagementForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = departmentsForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(departmentsForm);
            departmentsForm.Show();
        }

        // Вкладка участков
        private void SetupSitesTab(TabPage tabPage)
        {
            var sitesForm = new SitesManagementForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = sitesForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(sitesForm);
            sitesForm.Show();
        }

        // Вкладка объектов
        private void SetupObjectsTab(TabPage tabPage)
        {
            var objectsForm = new ObjectsManagementForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = objectsForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(objectsForm);
            objectsForm.Show();
        }

        // Вкладка персонала
        private void SetupPersonnelTab(TabPage tabPage)
        {
            var personnelForm = new PersonnelManagementForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = personnelForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(personnelForm);
            personnelForm.Show();
        }

        // Вкладка бригад
        private void SetupBrigadesTab(TabPage tabPage)
        {
            var brigadesForm = new BrigadesManagementForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = brigadesForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(brigadesForm);
            brigadesForm.Show();
        }

        // Вкладка техники
        private void SetupEquipmentTab(TabPage tabPage)
        {
            var equipmentForm = new EquipmentManagementForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = equipmentForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(equipmentForm);
            equipmentForm.Show();
        }

        // Вкладка графиков работ
        private void SetupSchedulesTab(TabPage tabPage)
        {
            var schedulesForm = new WorkSchedulesForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = schedulesForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(schedulesForm);
            schedulesForm.Show();
        }

        // Вкладка смет
        private void SetupEstimatesTab(TabPage tabPage)
        {
            var estimatesForm = new EstimatesManagementForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = estimatesForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(estimatesForm);
            estimatesForm.Show();
        }

        // Вкладка отчётов
        private void SetupReportsTab(TabPage tabPage)
        {
            var reportsForm = new ReportsForm(repository)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            tabForms[tabPage] = reportsForm;
            tabPage.Controls.Clear();
            tabPage.Controls.Add(reportsForm);
            reportsForm.Show();
        }
    }
}