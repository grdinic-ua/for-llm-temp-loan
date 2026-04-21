


  
using System;
using SubSonic;
using SubSonic.Schema;
using SubSonic.DataProviders;
using System.Data;

namespace TempLoan.Data{
	public partial class TempLoanDB{

        public StoredProcedure GetCurrentTermLoans(){
            StoredProcedure sp=new StoredProcedure("GetCurrentTermLoans",this.Provider);
            return sp;
        }
        public StoredProcedure GetInterestRateForDepartmentText(string departmenttext){
            StoredProcedure sp=new StoredProcedure("GetInterestRateForDepartmentText",this.Provider);
            sp.Command.AddParameter("departmenttext",departmenttext,DbType.AnsiString);
            return sp;
        }
        public StoredProcedure spGetMoneyTotals(){
            StoredProcedure sp=new StoredProcedure("spGetMoneyTotals",this.Provider);
            return sp;
        }
        public StoredProcedure spGetPastTermsLoanInstances(){
            StoredProcedure sp=new StoredProcedure("spGetPastTermsLoanInstances",this.Provider);
            return sp;
        }
        public StoredProcedure spGetSystemVariables(){
            StoredProcedure sp=new StoredProcedure("spGetSystemVariables",this.Provider);
            return sp;
        }
        public StoredProcedure spGetTempLoanInstance(int id){
            StoredProcedure sp=new StoredProcedure("spGetTempLoanInstance",this.Provider);
            sp.Command.AddParameter("id",id,DbType.Int32);
            return sp;
        }
        public StoredProcedure spGetUserRights(string NetId){
            StoredProcedure sp=new StoredProcedure("spGetUserRights",this.Provider);
            sp.Command.AddParameter("NetId",NetId,DbType.AnsiString);
            return sp;
        }
        public StoredProcedure spInsertTempLoanInstance(string term,string FirstName,string LastName,string StudentId,string DepartmentAccountNumber,decimal InterestFee,decimal LoanAmount,decimal AppFee,decimal TotalAmountFinanced,decimal InterestRate,decimal InterestFormula,decimal TotalOfPayments,decimal TotalFInanceCharges,string ApproverName,string ApproverPhone,decimal APR,DateTime DueInDays,string RequesterName,int FormStatusId){
            StoredProcedure sp=new StoredProcedure("spInsertTempLoanInstance",this.Provider);
            sp.Command.AddParameter("term",term,DbType.AnsiString);
            sp.Command.AddParameter("FirstName",FirstName,DbType.AnsiString);
            sp.Command.AddParameter("LastName",LastName,DbType.AnsiString);
            sp.Command.AddParameter("StudentId",StudentId,DbType.AnsiString);
            sp.Command.AddParameter("DepartmentAccountNumber",DepartmentAccountNumber,DbType.AnsiString);
            sp.Command.AddParameter("InterestFee",InterestFee,DbType.Decimal);
            sp.Command.AddParameter("LoanAmount",LoanAmount,DbType.Decimal);
            sp.Command.AddParameter("AppFee",AppFee,DbType.Decimal);
            sp.Command.AddParameter("TotalAmountFinanced",TotalAmountFinanced,DbType.Decimal);
            sp.Command.AddParameter("InterestRate",InterestRate,DbType.Decimal);
            sp.Command.AddParameter("InterestFormula",InterestFormula,DbType.Decimal);
            sp.Command.AddParameter("TotalOfPayments",TotalOfPayments,DbType.Decimal);
            sp.Command.AddParameter("TotalFInanceCharges",TotalFInanceCharges,DbType.Decimal);
            sp.Command.AddParameter("ApproverName",ApproverName,DbType.AnsiString);
            sp.Command.AddParameter("ApproverPhone",ApproverPhone,DbType.AnsiString);
            sp.Command.AddParameter("APR",APR,DbType.Decimal);
            sp.Command.AddParameter("DueInDays",DueInDays,DbType.DateTime);
            sp.Command.AddParameter("RequesterName",RequesterName,DbType.AnsiString);
            sp.Command.AddParameter("FormStatusId",FormStatusId,DbType.Int32);
            return sp;
        }
        public StoredProcedure spIsMoneyAvailable(decimal AmountOfMoney){
            StoredProcedure sp=new StoredProcedure("spIsMoneyAvailable",this.Provider);
            sp.Command.AddParameter("AmountOfMoney",AmountOfMoney,DbType.Decimal);
            return sp;
        }
        public StoredProcedure spUpdateApproverName(int TempLoanInstanceId,string ApproverName){
            StoredProcedure sp=new StoredProcedure("spUpdateApproverName",this.Provider);
            sp.Command.AddParameter("TempLoanInstanceId",TempLoanInstanceId,DbType.Int32);
            sp.Command.AddParameter("ApproverName",ApproverName,DbType.AnsiString);
            return sp;
        }
        public StoredProcedure UpdateTempLoanStatus(int TempLoanInstanceId,int Status,string Approver,string Bursar){
            StoredProcedure sp=new StoredProcedure("UpdateTempLoanStatus",this.Provider);
            sp.Command.AddParameter("TempLoanInstanceId",TempLoanInstanceId,DbType.Int32);
            sp.Command.AddParameter("Status",Status,DbType.Int32);
            sp.Command.AddParameter("Approver",Approver,DbType.AnsiString);
            sp.Command.AddParameter("Bursar",Bursar,DbType.AnsiString);
            return sp;
        }
	
	}
	
}
 