using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Oprim.Domain.Old.Models.Communications;
using Oprim.Domain.Old.Models.Communications.DecisionMinutes;
using Oprim.Domain.Old.Models.Contracting.CurrencyEscalation;
using Oprim.Domain.Old.Models.Contracting.Escalation;
using Oprim.Domain.Old.Models.Contracting.Invoices;
using Oprim.Domain.Old.Models.Contracting.ListPrices;
using Oprim.Domain.Old.Models.Contracting.Payments;
using Oprim.Domain.Old.Models.Dcc.Documents;
using Oprim.Domain.Old.Models.Dcc.DocumentTypes;
using Oprim.Domain.Old.Models.Dcc.FileManager;
using Oprim.Domain.Old.Models.Dcc.Letters;
using Oprim.Domain.Old.Models.Delay;
using Oprim.Domain.Old.Models.Organization;
using Oprim.Domain.Old.Models.Organization.Roles;
using Oprim.Domain.Old.Models.Organization.Stakeholders;
using Oprim.Domain.Old.Models.Payroll;
using Oprim.Domain.Old.Models.PMO.Activities;
using Oprim.Domain.Old.Models.PMO.Cost;
using Oprim.Domain.Old.Models.PMO.Risks;
using Oprim.Domain.Old.Models.PMO.Schedules;
using Oprim.Domain.Old.Models.PMO.Scope;
using Oprim.Domain.Old.Models.PMO.Tailoring.Actual;
using Oprim.Domain.Old.Models.PMO.Tailoring.Daily;
using Oprim.Domain.Old.Models.PMO.Tailoring.Plan;
using Oprim.Domain.Old.Models.PMO.Tailoring.ViewModel;
using Oprim.Domain.Old.Models.Projects;
using Oprim.Domain.Old.Models.Quality;
using Oprim.Domain.Old.Models.Resources;
using Oprim.Domain.Old.Models.Subcontractors;
using Oprim.Domain.Old.Models.Support;
using Oprim.Domain.Old.Models.Warehouses;
using Oprim.Domain.Old.Models.WorkFlow.WorkBases;
using Oprim.Domain.Old.Models.WorkFlow.Works;
using Oprim.Domain.Old.Security;

namespace Oprim.Domain.Database
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        #region Accounting
        public DbSet<ActualCost> ActualCosts { get; set; }
        #endregion

        #region Communication
        public DbSet<NotificationLog> NotificationLogs { get; set; }
        public DbSet<ProjectVisit> Visits { get; set; }
        #endregion

        #region Contracting

        #region Invoice
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceType> InvoiceTypes { get; set; }
        public DbSet<InvoiceTypeBaseArticle> InvoiceTypeBaseArticles { get; set; }
        
        public DbSet<InvoiceExtra> InvoiceExtras { get; set; }
        public DbSet<InvoiceTypeExtra> InvoiceTypeExtras { get; set; }
        #endregion

        #region ListPrice
        public DbSet<ContractField> ContractFields { get; set; }
        public DbSet<ContractFactor> ContractFactors { get; set; }
        public DbSet<ContractItem> ContractItems { get; set; }
        public DbSet<ContractItemGeneralPriceListRelation> ContractItemGeneralPriceListRelations { get; set; }
        public DbSet<ContractItemResource> ContractItemResources { get; set; }
        public DbSet<ContractItemMaterial> ContractItemMaterials { get; set; }
        public DbSet<ContractSection> ContractItemGroups { get; set; }
        #endregion


        //#region Payment
        public DbSet<Payment> Payments { get; set; }
        public DbSet<InvoicePayment> InvoicePayments { get; set; }
        //#endregion

        #region CurrencyEscalation
        public DbSet<CurrencyEscalationStatement> CurrencyEscalationStatements { get; set; }
        public DbSet<CurrencyEscalationStatementCover> CurrencyEscalationStatementCovers { get; set; }
        public DbSet<CurrencyEscalationStatementSection> CurrencyEscalationStatementSections { get; set; }
        #endregion

        #region Escalation
        public DbSet<EscalationStatement> EscalationStatements { get; set; }
        public DbSet<EscalationStatementCover> EscalationStatementCovers { get; set; }
        public DbSet<EscalationStatementSection> EscalationStatementSections { get; set; }
        #endregion
        #endregion

        #region DCC

        #region Document
        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentActivityLink> DocumentActivityLinks { get; set; }
        public DbSet<DocumentItem> DocumentItems { get; set; }
        public DbSet<DocumentField> DocumentFields { get; set; }
        public DbSet<DocumentSection> DocumentSections { get; set; }
        public DbSet<DocumentAttach> DocumentAttaches { get; set; }
        public DbSet<DocumentFileAttach> DocumentFileAttaches { get; set; }
        public DbSet<DocumentLetter> DocumentLetters { get; set; }
        public DbSet<DocumentDepartment> DocumentDepartments { get; set; }
        #endregion

        #region DocumentType
        public DbSet<DocumentType> DocumentTypes { get; set; }
        public DbSet<DocumentTypeProjectCode> DocumentTypeProjectCodes { get; set; }
        public DbSet<DocumentBase> DocumentBases { get; set; }
        public DbSet<DocumentBaseParameter> DocumentBaseParameters { get; set; }
        public DbSet<DocumentBasePredecessor> DocumentBasePredecessors { get; set; }
        public DbSet<DocumentItemSummary> DocumentItemSummaries { get; set; }
        public DbSet<DocumentItemSummaryItem> DocumentItemSummaryItems { get; set; }
        #endregion

        #region FileManager
        public DbSet<FileModel> FileModels { get; set; }
        public DbSet<FileType> FileTypes { get; set; }
        public DbSet<FileGroup> FileGroups { get; set; }
        #endregion

        #region Letter
        public DbSet<Letter> Letters { get; set; }
        public DbSet<LetterGroup> LetterGroups { get; set; }
        public DbSet<LetterSubjectGroup> LetterSubjectGroups { get; set; }
        #endregion

        #region DecisionMinute
        public DbSet<DecisionMinute> DecisionMinutes { get; set; }
        public DbSet<DecisionMinuteItem> DecisionMinuteItems { get; set; }
        public DbSet<DecisionMinuteItemGroup> DecisionMinuteItemGroups { get; set; }
        public DbSet<DecisionMinuteStakeholder> DecisionMinuteStakeholders { get; set; }
        #endregion

        #endregion

        #region Organization

        #region Stakeholder
        public DbSet<Stakeholder> Stakeholders { get; set; }
        public DbSet<StakeholderGroup> StakeholderGroups { get; set; }
        public DbSet<ProjectStakeholder> ProjectStakeholders { get; set; }
        #endregion

        #region Role
        public DbSet<ComponentRole> ComponentRoles { get; set; }
        public DbSet<OrganizationRole> OrganizationRoles { get; set; }
        #endregion

        #region Permissions
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<OprimRole> OprimRoles { get; set; }
        public DbSet<OprimUserRole> OprimUserRoles { get; set; }
        #endregion

        #endregion

        #region PMO

        #region Activity
        public DbSet<ProjectItem> ProjectItems { get; set; }
        public DbSet<ProjectItemResource> ProjectItemResources { get; set; }
        public DbSet<ProjectItemContractLink> ProjectItemContractLinks { get; set; }
        public DbSet<ScheduleActivityDeliverable> ScheduleActivityDeliverables { get; set; }
        #endregion

        #region Cost
        public DbSet<ProjectCbs> ProjectCbses { get; set; }
        #endregion

        #region Risk
        public DbSet<ProjectInsurance> ProjectInsurances { get; set; }
        public DbSet<ProjectThreat> ProjectThreats { get; set; }
        public DbSet<ProjectThreatForecastActivity> ProjectThreatActivities { get; set; }

        public DbSet<RiskType> RiskTypes { get; set; }
        #endregion

        #region Schedule
        public DbSet<ProjectSchedule> Schedules { get; set; }
        public DbSet<ScheduleWbs> ProjectScheduleWbses { get; set; }
        public DbSet<ScheduleActivity> ScheduleActivities { get; set; }
        public DbSet<ScheduleActivityEarn> ScheduleActivityEarns { get; set; }
        public DbSet<ScheduleActivityResource> ScheduleActivityResources { get; set; }
        public DbSet<ProjectResource> ProjectResources { get; set; }
        public DbSet<Reschedule> ProjectReschedules { get; set; }
        public DbSet<RescheduleActivity> RescheduleActivities { get; set; }
        #endregion

        #region Scope
        public DbSet<ProjectWbs> ProjectWbses { get; set; }
        public DbSet<ProjectChange> ProjectChanges { get; set; }
        public DbSet<ProjectDepartment> ProjectDepartments { get; set; }
        public DbSet<ProjectDepartmentItem> ProjectDepartmentItems { get; set; }
        public DbSet<ProjectDeliverable> ProjectDeliverables { get; set; }
        #endregion

        #region Delay
        public DbSet<DelayItem> DelayItems { get; set; }
        public DbSet<DelayItemDocument> DelayItemDocuments { get; set; }
        public DbSet<DelayItemLetter> DelayItemLetters { get; set; }

        public DbSet<DelayScenario> DelayScenarios { get; set; }
        public DbSet<DelayScenarioItem> DelayScenarioItems { get; set; }

        public DbSet<DelayScenarioFinancialArticle> DelayScenarioFinancialArticles { get; set; }
        #endregion

        #region Tailoring

        #region Actual
        public DbSet<ScheduleActivityActualCost> ProjectActivityActualCosts { get; set; }
        public DbSet<ScheduleActivityActualEarn> ProjectActivityActualEarns { get; set; }
        public DbSet<ScheduleActivityActualProgress> ProjectActivityActualProgresses { get; set; }
        public DbSet<DeliverableActualProgress> DeliverableActualProgresses { get; set; }
        public DbSet<ProjectOverheadActualCost> ProjectOverheadActualCosts { get; set; }
        public DbSet<ProjectDayActualResource> ProjectDayActualResources { get; set; }
        #endregion

        #region Daily
        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportActivity> ReportActivities { get; set; }
        public DbSet<ReportActivityResource> ReportActivityResources { get; set; }
        public DbSet<ReportActivityThreat> ReportActivityThreats { get; set; }
        public DbSet<ReportOverheadResource> ReportOverheadResources { get; set; }
        public DbSet<DayThreatAudit> DayThreatAudits { get; set; }
        public DbSet<DayThreatAuditViewModel> DayThreatAuditViews { get; }
        #endregion

        #region Plan
        public DbSet<ProjectDay> ProjectDays { get; set; }
        public DbSet<ProjectDayResource> ProjectDayResources { get; set; }
        #endregion

        #endregion

        #endregion

        #region Projects
        public DbSet<ProjectRelation> ProjectRelations { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectCalendar> ProjectCalendars { get; set; }
        public DbSet<ProjectCalendarHoliday> ProjectCalendarHolidays { get; set; }
        public DbSet<ProjectCalendarAvailable> ProjectCalendarAvailables { get; set; }
        #endregion

        #region Resource

        #region General
        public DbSet<CustomAllocationMode> CustomAllocationModes { get; set; }
        public DbSet<CustomAllocationModeArticle> CustomAllocationModeArticles { get; set; }
        #endregion

        public DbSet<Resource> Resources { get; set; }

        public DbSet<MachineMaintenance> MachineMaintenance { get; set; }

        public DbSet<Warehouse> Warehouses { get; set; }

        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<MaterialTypeSpecification> MaterialTypeSpecifications { get; set; }

        public DbSet<Material> Materials { get; set; }
        public DbSet<MaterialSpecification> MaterialSpecifications { get; set; }


        public DbSet<ProjectMaterialVendor> ProjectMaterialVendors { get; set; }
        public DbSet<MaterialDeal> MaterialDeals { get; set; }
        #endregion

        #region General
        // public DbSet<CultureResource> CultureResources { get; set; }
        // public DbSet<Unit> Units { get; set; }
        // public DbSet<WeatherType> WeatherTypes { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        #endregion

        #region Subcontractor
        public DbSet<Subcontractor> Subcontractors { get; set; }

        public DbSet<SubcontractorContract> SubcontractorContracts { get; set; }
        public DbSet<SubcontractorContractAddendum> SubcontractorContractAddendums { get; set; }
        public DbSet<SubcontractorContractItem> SubcontractorContractItems { get; set; }

        public DbSet<SubcontractorStatement> SubcontractorStatements { get; set; }
        public DbSet<SubcontractorStatementExtra> SubcontractorStatementExtras { get; set; }
        public DbSet<SubcontractorStatementItem> SubcontractorStatementItems { get; set; }


        #region SubcontractorType
        public DbSet<SubcontractorContractBaseExtra> SubcontractorContractTypeExtras { get; set; }
        #endregion

        #endregion

        #region Works
        public DbSet<Work> Works { get; set; }
        public DbSet<WorkArticle> WorkArticles { get; set; }
        public DbSet<WorkBase> WorkBases { get; set; }
        public DbSet<WorkBaseArticle> WorkBaseArticles { get; set; }
        public DbSet<ScheduleWork> ScheduleWorks { get; set; }
        public DbSet<ScheduleWorkArticle> ScheduleWorkArticles { get; set; }
        #endregion

        #region Payroll
        public DbSet<PayrollBenefitType> PayrollBenefitTypes { get; set; }

        public DbSet<PayrollBase> PayrollBases { get; set; }
        public DbSet<PayrollBaseBenefit> PayrollBaseBenefits { get; set; }

        public DbSet<HumanPayrollContract> HumanPayrollContracts { get; set; }
        public DbSet<HumanPayrollContractBaseBenefit> HumanPayrollContractBaseBenefits { get; set; }
        public DbSet<HumanPayrollTime> HumanPayrollTimes { get; set; }
        public DbSet<HumanPayrollArticle> HumanPayrollArticles { get; set; }
        public DbSet<HumanPayrollBenefitArticle> HumanPayrollBenefitArticles { get; set; }
        public DbSet<HumanPayrollVacation> HumanPayrollVacations { get; set; }
        public DbSet<HumanPayrollLoan> HumanPayrollLoans { get; set; }
        public DbSet<HumanPayrollPayment> HumanPayrollPayments { get; set; }


        #endregion

        #region Quality
        public DbSet<PunchItem> PunchItems { get; set; }
        #endregion
    }
}
