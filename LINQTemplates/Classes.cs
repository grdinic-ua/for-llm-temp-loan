


using System;
using System.ComponentModel;
using System.Linq;

namespace TempLoan.Data
{
    
    
    
    
    /// <summary>
    /// A class which represents the vwMoneyTotal table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.vwMoneyTotal 
    /// </summary>

	public partial class vwMoneyTotal: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public vwMoneyTotal(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnMoneyPoolTotalChanging(decimal? value);
        partial void OnMoneyPoolTotalChanged();
		
		private decimal? _MoneyPoolTotal;
		public decimal? MoneyPoolTotal { 
		    get{
		        return _MoneyPoolTotal;
		    } 
		    set{
		        this.OnMoneyPoolTotalChanging(value);
                this.SendPropertyChanging();
                this._MoneyPoolTotal = value;
                this.SendPropertyChanged("MoneyPoolTotal");
                this.OnMoneyPoolTotalChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the TempLoanInstances_OLD table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.TempLoanInstances_OLD 
    /// </summary>

	public partial class TempLoanInstances_OLD: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public TempLoanInstances_OLD(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnTermLoanInstanceIdChanging(int value);
        partial void OnTermLoanInstanceIdChanged();
		
		private int _TermLoanInstanceId;
		public int TermLoanInstanceId { 
		    get{
		        return _TermLoanInstanceId;
		    } 
		    set{
		        this.OnTermLoanInstanceIdChanging(value);
                this.SendPropertyChanging();
                this._TermLoanInstanceId = value;
                this.SendPropertyChanged("TermLoanInstanceId");
                this.OnTermLoanInstanceIdChanged();
		    }
		}
		
        partial void OnTermChanging(string value);
        partial void OnTermChanged();
		
		private string _Term;
		public string Term { 
		    get{
		        return _Term;
		    } 
		    set{
		        this.OnTermChanging(value);
                this.SendPropertyChanging();
                this._Term = value;
                this.SendPropertyChanged("Term");
                this.OnTermChanged();
		    }
		}
		
        partial void OnFirstNameChanging(string value);
        partial void OnFirstNameChanged();
		
		private string _FirstName;
		public string FirstName { 
		    get{
		        return _FirstName;
		    } 
		    set{
		        this.OnFirstNameChanging(value);
                this.SendPropertyChanging();
                this._FirstName = value;
                this.SendPropertyChanged("FirstName");
                this.OnFirstNameChanged();
		    }
		}
		
        partial void OnLastNameChanging(string value);
        partial void OnLastNameChanged();
		
		private string _LastName;
		public string LastName { 
		    get{
		        return _LastName;
		    } 
		    set{
		        this.OnLastNameChanging(value);
                this.SendPropertyChanging();
                this._LastName = value;
                this.SendPropertyChanged("LastName");
                this.OnLastNameChanged();
		    }
		}
		
        partial void OnStudentIdChanging(string value);
        partial void OnStudentIdChanged();
		
		private string _StudentId;
		public string StudentId { 
		    get{
		        return _StudentId;
		    } 
		    set{
		        this.OnStudentIdChanging(value);
                this.SendPropertyChanging();
                this._StudentId = value;
                this.SendPropertyChanged("StudentId");
                this.OnStudentIdChanged();
		    }
		}
		
        partial void OnDepartmentAccountNumberChanging(string value);
        partial void OnDepartmentAccountNumberChanged();
		
		private string _DepartmentAccountNumber;
		public string DepartmentAccountNumber { 
		    get{
		        return _DepartmentAccountNumber;
		    } 
		    set{
		        this.OnDepartmentAccountNumberChanging(value);
                this.SendPropertyChanging();
                this._DepartmentAccountNumber = value;
                this.SendPropertyChanged("DepartmentAccountNumber");
                this.OnDepartmentAccountNumberChanged();
		    }
		}
		
        partial void OnApproverNameChanging(string value);
        partial void OnApproverNameChanged();
		
		private string _ApproverName;
		public string ApproverName { 
		    get{
		        return _ApproverName;
		    } 
		    set{
		        this.OnApproverNameChanging(value);
                this.SendPropertyChanging();
                this._ApproverName = value;
                this.SendPropertyChanged("ApproverName");
                this.OnApproverNameChanged();
		    }
		}
		
        partial void OnApproverPhoneChanging(string value);
        partial void OnApproverPhoneChanged();
		
		private string _ApproverPhone;
		public string ApproverPhone { 
		    get{
		        return _ApproverPhone;
		    } 
		    set{
		        this.OnApproverPhoneChanging(value);
                this.SendPropertyChanging();
                this._ApproverPhone = value;
                this.SendPropertyChanged("ApproverPhone");
                this.OnApproverPhoneChanged();
		    }
		}
		
        partial void OnInterestFeeChanging(decimal value);
        partial void OnInterestFeeChanged();
		
		private decimal _InterestFee;
		public decimal InterestFee { 
		    get{
		        return _InterestFee;
		    } 
		    set{
		        this.OnInterestFeeChanging(value);
                this.SendPropertyChanging();
                this._InterestFee = value;
                this.SendPropertyChanged("InterestFee");
                this.OnInterestFeeChanged();
		    }
		}
		
        partial void OnLoanAmountChanging(decimal value);
        partial void OnLoanAmountChanged();
		
		private decimal _LoanAmount;
		public decimal LoanAmount { 
		    get{
		        return _LoanAmount;
		    } 
		    set{
		        this.OnLoanAmountChanging(value);
                this.SendPropertyChanging();
                this._LoanAmount = value;
                this.SendPropertyChanged("LoanAmount");
                this.OnLoanAmountChanged();
		    }
		}
		
        partial void OnAppFeeChanging(decimal value);
        partial void OnAppFeeChanged();
		
		private decimal _AppFee;
		public decimal AppFee { 
		    get{
		        return _AppFee;
		    } 
		    set{
		        this.OnAppFeeChanging(value);
                this.SendPropertyChanging();
                this._AppFee = value;
                this.SendPropertyChanged("AppFee");
                this.OnAppFeeChanged();
		    }
		}
		
        partial void OnTotalAmountFinancedChanging(decimal value);
        partial void OnTotalAmountFinancedChanged();
		
		private decimal _TotalAmountFinanced;
		public decimal TotalAmountFinanced { 
		    get{
		        return _TotalAmountFinanced;
		    } 
		    set{
		        this.OnTotalAmountFinancedChanging(value);
                this.SendPropertyChanging();
                this._TotalAmountFinanced = value;
                this.SendPropertyChanged("TotalAmountFinanced");
                this.OnTotalAmountFinancedChanged();
		    }
		}
		
        partial void OnInterestRateChanging(decimal value);
        partial void OnInterestRateChanged();
		
		private decimal _InterestRate;
		public decimal InterestRate { 
		    get{
		        return _InterestRate;
		    } 
		    set{
		        this.OnInterestRateChanging(value);
                this.SendPropertyChanging();
                this._InterestRate = value;
                this.SendPropertyChanged("InterestRate");
                this.OnInterestRateChanged();
		    }
		}
		
        partial void OnInterestFormulaChanging(decimal value);
        partial void OnInterestFormulaChanged();
		
		private decimal _InterestFormula;
		public decimal InterestFormula { 
		    get{
		        return _InterestFormula;
		    } 
		    set{
		        this.OnInterestFormulaChanging(value);
                this.SendPropertyChanging();
                this._InterestFormula = value;
                this.SendPropertyChanged("InterestFormula");
                this.OnInterestFormulaChanged();
		    }
		}
		
        partial void OnTotalOfPaymentsChanging(decimal value);
        partial void OnTotalOfPaymentsChanged();
		
		private decimal _TotalOfPayments;
		public decimal TotalOfPayments { 
		    get{
		        return _TotalOfPayments;
		    } 
		    set{
		        this.OnTotalOfPaymentsChanging(value);
                this.SendPropertyChanging();
                this._TotalOfPayments = value;
                this.SendPropertyChanged("TotalOfPayments");
                this.OnTotalOfPaymentsChanged();
		    }
		}
		
        partial void OnTotalFinanceChargesChanging(decimal value);
        partial void OnTotalFinanceChargesChanged();
		
		private decimal _TotalFinanceCharges;
		public decimal TotalFinanceCharges { 
		    get{
		        return _TotalFinanceCharges;
		    } 
		    set{
		        this.OnTotalFinanceChargesChanging(value);
                this.SendPropertyChanging();
                this._TotalFinanceCharges = value;
                this.SendPropertyChanged("TotalFinanceCharges");
                this.OnTotalFinanceChargesChanged();
		    }
		}
		
        partial void OnAPRChanging(decimal value);
        partial void OnAPRChanged();
		
		private decimal _APR;
		public decimal APR { 
		    get{
		        return _APR;
		    } 
		    set{
		        this.OnAPRChanging(value);
                this.SendPropertyChanging();
                this._APR = value;
                this.SendPropertyChanged("APR");
                this.OnAPRChanged();
		    }
		}
		
        partial void OnDueIn30DaysDateChanging(DateTime value);
        partial void OnDueIn30DaysDateChanged();
		
		private DateTime _DueIn30DaysDate;
		public DateTime DueIn30DaysDate { 
		    get{
		        return _DueIn30DaysDate;
		    } 
		    set{
		        this.OnDueIn30DaysDateChanging(value);
                this.SendPropertyChanging();
                this._DueIn30DaysDate = value;
                this.SendPropertyChanged("DueIn30DaysDate");
                this.OnDueIn30DaysDateChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the vwMoneyUsed table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.vwMoneyUsed 
    /// </summary>

	public partial class vwMoneyUsed: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public vwMoneyUsed(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnTotalAmountUsedChanging(decimal value);
        partial void OnTotalAmountUsedChanged();
		
		private decimal _TotalAmountUsed;
		public decimal TotalAmountUsed { 
		    get{
		        return _TotalAmountUsed;
		    } 
		    set{
		        this.OnTotalAmountUsedChanging(value);
                this.SendPropertyChanging();
                this._TotalAmountUsed = value;
                this.SendPropertyChanged("TotalAmountUsed");
                this.OnTotalAmountUsedChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the AvailableTerms table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.AvailableTerm 
    /// </summary>

	public partial class AvailableTerm: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public AvailableTerm(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnAvailableTermIdChanging(int value);
        partial void OnAvailableTermIdChanged();
		
		private int _AvailableTermId;
		public int AvailableTermId { 
		    get{
		        return _AvailableTermId;
		    } 
		    set{
		        this.OnAvailableTermIdChanging(value);
                this.SendPropertyChanging();
                this._AvailableTermId = value;
                this.SendPropertyChanged("AvailableTermId");
                this.OnAvailableTermIdChanged();
		    }
		}
		
        partial void OnTermChanging(string value);
        partial void OnTermChanged();
		
		private string _Term;
		public string Term { 
		    get{
		        return _Term;
		    } 
		    set{
		        this.OnTermChanging(value);
                this.SendPropertyChanging();
                this._Term = value;
                this.SendPropertyChanged("Term");
                this.OnTermChanged();
		    }
		}
		
        partial void OnIsActiveChanging(bool? value);
        partial void OnIsActiveChanged();
		
		private bool? _IsActive;
		public bool? IsActive { 
		    get{
		        return _IsActive;
		    } 
		    set{
		        this.OnIsActiveChanging(value);
                this.SendPropertyChanging();
                this._IsActive = value;
                this.SendPropertyChanged("IsActive");
                this.OnIsActiveChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the MoneyRemoved table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.MoneyRemoved 
    /// </summary>

	public partial class MoneyRemoved: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public MoneyRemoved(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnMoneyRemovedIdChanging(int value);
        partial void OnMoneyRemovedIdChanged();
		
		private int _MoneyRemovedId;
		public int MoneyRemovedId { 
		    get{
		        return _MoneyRemovedId;
		    } 
		    set{
		        this.OnMoneyRemovedIdChanging(value);
                this.SendPropertyChanging();
                this._MoneyRemovedId = value;
                this.SendPropertyChanged("MoneyRemovedId");
                this.OnMoneyRemovedIdChanged();
		    }
		}
		
        partial void OnTempLoadInstanceIdChanging(int value);
        partial void OnTempLoadInstanceIdChanged();
		
		private int _TempLoadInstanceId;
		public int TempLoadInstanceId { 
		    get{
		        return _TempLoadInstanceId;
		    } 
		    set{
		        this.OnTempLoadInstanceIdChanging(value);
                this.SendPropertyChanging();
                this._TempLoadInstanceId = value;
                this.SendPropertyChanged("TempLoadInstanceId");
                this.OnTempLoadInstanceIdChanged();
		    }
		}
		
        partial void OnDateOfVerificationChanging(DateTime? value);
        partial void OnDateOfVerificationChanged();
		
		private DateTime? _DateOfVerification;
		public DateTime? DateOfVerification { 
		    get{
		        return _DateOfVerification;
		    } 
		    set{
		        this.OnDateOfVerificationChanging(value);
                this.SendPropertyChanging();
                this._DateOfVerification = value;
                this.SendPropertyChanged("DateOfVerification");
                this.OnDateOfVerificationChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the DepartmentAccounts table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.DepartmentAccount 
    /// </summary>

	public partial class DepartmentAccount: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public DepartmentAccount(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnDepartmentAccountIdChanging(int value);
        partial void OnDepartmentAccountIdChanged();
		
		private int _DepartmentAccountId;
		public int DepartmentAccountId { 
		    get{
		        return _DepartmentAccountId;
		    } 
		    set{
		        this.OnDepartmentAccountIdChanging(value);
                this.SendPropertyChanging();
                this._DepartmentAccountId = value;
                this.SendPropertyChanged("DepartmentAccountId");
                this.OnDepartmentAccountIdChanged();
		    }
		}
		
        partial void OnAccountNumberChanging(string value);
        partial void OnAccountNumberChanged();
		
		private string _AccountNumber;
		public string AccountNumber { 
		    get{
		        return _AccountNumber;
		    } 
		    set{
		        this.OnAccountNumberChanging(value);
                this.SendPropertyChanging();
                this._AccountNumber = value;
                this.SendPropertyChanged("AccountNumber");
                this.OnAccountNumberChanged();
		    }
		}
		
        partial void OnAccountNameChanging(string value);
        partial void OnAccountNameChanged();
		
		private string _AccountName;
		public string AccountName { 
		    get{
		        return _AccountName;
		    } 
		    set{
		        this.OnAccountNameChanging(value);
                this.SendPropertyChanging();
                this._AccountName = value;
                this.SendPropertyChanged("AccountName");
                this.OnAccountNameChanged();
		    }
		}
		
        partial void OnInterestRateChanging(decimal value);
        partial void OnInterestRateChanged();
		
		private decimal _InterestRate;
		public decimal InterestRate { 
		    get{
		        return _InterestRate;
		    } 
		    set{
		        this.OnInterestRateChanging(value);
                this.SendPropertyChanging();
                this._InterestRate = value;
                this.SendPropertyChanged("InterestRate");
                this.OnInterestRateChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the AcctsImported table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.AcctsImported 
    /// </summary>

	public partial class AcctsImported: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public AcctsImported(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnAccountNumberChanging(double? value);
        partial void OnAccountNumberChanged();
		
		private double? _AccountNumber;
		public double? AccountNumber { 
		    get{
		        return _AccountNumber;
		    } 
		    set{
		        this.OnAccountNumberChanging(value);
                this.SendPropertyChanging();
                this._AccountNumber = value;
                this.SendPropertyChanged("AccountNumber");
                this.OnAccountNumberChanged();
		    }
		}
		
        partial void OnAccountNameChanging(string value);
        partial void OnAccountNameChanged();
		
		private string _AccountName;
		public string AccountName { 
		    get{
		        return _AccountName;
		    } 
		    set{
		        this.OnAccountNameChanging(value);
                this.SendPropertyChanging();
                this._AccountName = value;
                this.SendPropertyChanged("AccountName");
                this.OnAccountNameChanged();
		    }
		}
		
        partial void OnInterestRateChanging(double? value);
        partial void OnInterestRateChanged();
		
		private double? _InterestRate;
		public double? InterestRate { 
		    get{
		        return _InterestRate;
		    } 
		    set{
		        this.OnInterestRateChanging(value);
                this.SendPropertyChanging();
                this._InterestRate = value;
                this.SendPropertyChanged("InterestRate");
                this.OnInterestRateChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the TempLoanUsers table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.TempLoanUser 
    /// </summary>

	public partial class TempLoanUser: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public TempLoanUser(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnTempLoanUserIdChanging(int value);
        partial void OnTempLoanUserIdChanged();
		
		private int _TempLoanUserId;
		public int TempLoanUserId { 
		    get{
		        return _TempLoanUserId;
		    } 
		    set{
		        this.OnTempLoanUserIdChanging(value);
                this.SendPropertyChanging();
                this._TempLoanUserId = value;
                this.SendPropertyChanged("TempLoanUserId");
                this.OnTempLoanUserIdChanged();
		    }
		}
		
        partial void OnWebAuthIdChanging(string value);
        partial void OnWebAuthIdChanged();
		
		private string _WebAuthId;
		public string WebAuthId { 
		    get{
		        return _WebAuthId;
		    } 
		    set{
		        this.OnWebAuthIdChanging(value);
                this.SendPropertyChanging();
                this._WebAuthId = value;
                this.SendPropertyChanged("WebAuthId");
                this.OnWebAuthIdChanged();
		    }
		}
		
        partial void OnNameForFormChanging(string value);
        partial void OnNameForFormChanged();
		
		private string _NameForForm;
		public string NameForForm { 
		    get{
		        return _NameForForm;
		    } 
		    set{
		        this.OnNameForFormChanging(value);
                this.SendPropertyChanging();
                this._NameForForm = value;
                this.SendPropertyChanged("NameForForm");
                this.OnNameForFormChanged();
		    }
		}
		
        partial void OnPhoneForFormChanging(string value);
        partial void OnPhoneForFormChanged();
		
		private string _PhoneForForm;
		public string PhoneForForm { 
		    get{
		        return _PhoneForForm;
		    } 
		    set{
		        this.OnPhoneForFormChanging(value);
                this.SendPropertyChanging();
                this._PhoneForForm = value;
                this.SendPropertyChanged("PhoneForForm");
                this.OnPhoneForFormChanged();
		    }
		}
		
        partial void OnUserRoleChanging(int value);
        partial void OnUserRoleChanged();
		
		private int _UserRole;
		public int UserRole { 
		    get{
		        return _UserRole;
		    } 
		    set{
		        this.OnUserRoleChanging(value);
                this.SendPropertyChanging();
                this._UserRole = value;
                this.SendPropertyChanged("UserRole");
                this.OnUserRoleChanged();
		    }
		}
		
        partial void OnIsActiveChanging(bool value);
        partial void OnIsActiveChanged();
		
		private bool _IsActive;
		public bool IsActive { 
		    get{
		        return _IsActive;
		    } 
		    set{
		        this.OnIsActiveChanging(value);
                this.SendPropertyChanging();
                this._IsActive = value;
                this.SendPropertyChanged("IsActive");
                this.OnIsActiveChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the TempLoanInstances table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.TempLoanInstance 
    /// </summary>

	public partial class TempLoanInstance: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public TempLoanInstance(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnTermLoanInstanceIdChanging(int value);
        partial void OnTermLoanInstanceIdChanged();
		
		private int _TermLoanInstanceId;
		public int TermLoanInstanceId { 
		    get{
		        return _TermLoanInstanceId;
		    } 
		    set{
		        this.OnTermLoanInstanceIdChanging(value);
                this.SendPropertyChanging();
                this._TermLoanInstanceId = value;
                this.SendPropertyChanged("TermLoanInstanceId");
                this.OnTermLoanInstanceIdChanged();
		    }
		}
		
        partial void OnTermChanging(string value);
        partial void OnTermChanged();
		
		private string _Term;
		public string Term { 
		    get{
		        return _Term;
		    } 
		    set{
		        this.OnTermChanging(value);
                this.SendPropertyChanging();
                this._Term = value;
                this.SendPropertyChanged("Term");
                this.OnTermChanged();
		    }
		}
		
        partial void OnLastNameChanging(string value);
        partial void OnLastNameChanged();
		
		private string _LastName;
		public string LastName { 
		    get{
		        return _LastName;
		    } 
		    set{
		        this.OnLastNameChanging(value);
                this.SendPropertyChanging();
                this._LastName = value;
                this.SendPropertyChanged("LastName");
                this.OnLastNameChanged();
		    }
		}
		
        partial void OnFirstNameChanging(string value);
        partial void OnFirstNameChanged();
		
		private string _FirstName;
		public string FirstName { 
		    get{
		        return _FirstName;
		    } 
		    set{
		        this.OnFirstNameChanging(value);
                this.SendPropertyChanging();
                this._FirstName = value;
                this.SendPropertyChanged("FirstName");
                this.OnFirstNameChanged();
		    }
		}
		
        partial void OnStudentIdChanging(string value);
        partial void OnStudentIdChanged();
		
		private string _StudentId;
		public string StudentId { 
		    get{
		        return _StudentId;
		    } 
		    set{
		        this.OnStudentIdChanging(value);
                this.SendPropertyChanging();
                this._StudentId = value;
                this.SendPropertyChanged("StudentId");
                this.OnStudentIdChanged();
		    }
		}
		
        partial void OnDepartmentAccountNumberChanging(string value);
        partial void OnDepartmentAccountNumberChanged();
		
		private string _DepartmentAccountNumber;
		public string DepartmentAccountNumber { 
		    get{
		        return _DepartmentAccountNumber;
		    } 
		    set{
		        this.OnDepartmentAccountNumberChanging(value);
                this.SendPropertyChanging();
                this._DepartmentAccountNumber = value;
                this.SendPropertyChanged("DepartmentAccountNumber");
                this.OnDepartmentAccountNumberChanged();
		    }
		}
		
        partial void OnTotalAmountFinancedChanging(decimal value);
        partial void OnTotalAmountFinancedChanged();
		
		private decimal _TotalAmountFinanced;
		public decimal TotalAmountFinanced { 
		    get{
		        return _TotalAmountFinanced;
		    } 
		    set{
		        this.OnTotalAmountFinancedChanging(value);
                this.SendPropertyChanging();
                this._TotalAmountFinanced = value;
                this.SendPropertyChanged("TotalAmountFinanced");
                this.OnTotalAmountFinancedChanged();
		    }
		}
		
        partial void OnTotalFinanceChargesChanging(decimal value);
        partial void OnTotalFinanceChargesChanged();
		
		private decimal _TotalFinanceCharges;
		public decimal TotalFinanceCharges { 
		    get{
		        return _TotalFinanceCharges;
		    } 
		    set{
		        this.OnTotalFinanceChargesChanging(value);
                this.SendPropertyChanging();
                this._TotalFinanceCharges = value;
                this.SendPropertyChanged("TotalFinanceCharges");
                this.OnTotalFinanceChargesChanged();
		    }
		}
		
        partial void OnTotalOfPaymentsChanging(decimal value);
        partial void OnTotalOfPaymentsChanged();
		
		private decimal _TotalOfPayments;
		public decimal TotalOfPayments { 
		    get{
		        return _TotalOfPayments;
		    } 
		    set{
		        this.OnTotalOfPaymentsChanging(value);
                this.SendPropertyChanging();
                this._TotalOfPayments = value;
                this.SendPropertyChanged("TotalOfPayments");
                this.OnTotalOfPaymentsChanged();
		    }
		}
		
        partial void OnAPRChanging(decimal value);
        partial void OnAPRChanged();
		
		private decimal _APR;
		public decimal APR { 
		    get{
		        return _APR;
		    } 
		    set{
		        this.OnAPRChanging(value);
                this.SendPropertyChanging();
                this._APR = value;
                this.SendPropertyChanged("APR");
                this.OnAPRChanged();
		    }
		}
		
        partial void OnDueIn30DaysDateChanging(DateTime value);
        partial void OnDueIn30DaysDateChanged();
		
		private DateTime _DueIn30DaysDate;
		public DateTime DueIn30DaysDate { 
		    get{
		        return _DueIn30DaysDate;
		    } 
		    set{
		        this.OnDueIn30DaysDateChanging(value);
                this.SendPropertyChanging();
                this._DueIn30DaysDate = value;
                this.SendPropertyChanged("DueIn30DaysDate");
                this.OnDueIn30DaysDateChanged();
		    }
		}
		
        partial void OnRequesterNameChanging(string value);
        partial void OnRequesterNameChanged();
		
		private string _RequesterName;
		public string RequesterName { 
		    get{
		        return _RequesterName;
		    } 
		    set{
		        this.OnRequesterNameChanging(value);
                this.SendPropertyChanging();
                this._RequesterName = value;
                this.SendPropertyChanged("RequesterName");
                this.OnRequesterNameChanged();
		    }
		}
		
        partial void OnDateSubmittedChanging(DateTime? value);
        partial void OnDateSubmittedChanged();
		
		private DateTime? _DateSubmitted;
		public DateTime? DateSubmitted { 
		    get{
		        return _DateSubmitted;
		    } 
		    set{
		        this.OnDateSubmittedChanging(value);
                this.SendPropertyChanging();
                this._DateSubmitted = value;
                this.SendPropertyChanged("DateSubmitted");
                this.OnDateSubmittedChanged();
		    }
		}
		
        partial void OnInterestFormulaChanging(decimal value);
        partial void OnInterestFormulaChanged();
		
		private decimal _InterestFormula;
		public decimal InterestFormula { 
		    get{
		        return _InterestFormula;
		    } 
		    set{
		        this.OnInterestFormulaChanging(value);
                this.SendPropertyChanging();
                this._InterestFormula = value;
                this.SendPropertyChanged("InterestFormula");
                this.OnInterestFormulaChanged();
		    }
		}
		
        partial void OnApproverNameChanging(string value);
        partial void OnApproverNameChanged();
		
		private string _ApproverName;
		public string ApproverName { 
		    get{
		        return _ApproverName;
		    } 
		    set{
		        this.OnApproverNameChanging(value);
                this.SendPropertyChanging();
                this._ApproverName = value;
                this.SendPropertyChanged("ApproverName");
                this.OnApproverNameChanged();
		    }
		}
		
        partial void OnApproverPhoneChanging(string value);
        partial void OnApproverPhoneChanged();
		
		private string _ApproverPhone;
		public string ApproverPhone { 
		    get{
		        return _ApproverPhone;
		    } 
		    set{
		        this.OnApproverPhoneChanging(value);
                this.SendPropertyChanging();
                this._ApproverPhone = value;
                this.SendPropertyChanged("ApproverPhone");
                this.OnApproverPhoneChanged();
		    }
		}
		
        partial void OnInterestFeeChanging(decimal value);
        partial void OnInterestFeeChanged();
		
		private decimal _InterestFee;
		public decimal InterestFee { 
		    get{
		        return _InterestFee;
		    } 
		    set{
		        this.OnInterestFeeChanging(value);
                this.SendPropertyChanging();
                this._InterestFee = value;
                this.SendPropertyChanged("InterestFee");
                this.OnInterestFeeChanged();
		    }
		}
		
        partial void OnLoanAmountChanging(decimal value);
        partial void OnLoanAmountChanged();
		
		private decimal _LoanAmount;
		public decimal LoanAmount { 
		    get{
		        return _LoanAmount;
		    } 
		    set{
		        this.OnLoanAmountChanging(value);
                this.SendPropertyChanging();
                this._LoanAmount = value;
                this.SendPropertyChanged("LoanAmount");
                this.OnLoanAmountChanged();
		    }
		}
		
        partial void OnAppFeeChanging(decimal value);
        partial void OnAppFeeChanged();
		
		private decimal _AppFee;
		public decimal AppFee { 
		    get{
		        return _AppFee;
		    } 
		    set{
		        this.OnAppFeeChanging(value);
                this.SendPropertyChanging();
                this._AppFee = value;
                this.SendPropertyChanged("AppFee");
                this.OnAppFeeChanged();
		    }
		}
		
        partial void OnInterestRateChanging(decimal value);
        partial void OnInterestRateChanged();
		
		private decimal _InterestRate;
		public decimal InterestRate { 
		    get{
		        return _InterestRate;
		    } 
		    set{
		        this.OnInterestRateChanging(value);
                this.SendPropertyChanging();
                this._InterestRate = value;
                this.SendPropertyChanged("InterestRate");
                this.OnInterestRateChanged();
		    }
		}
		
        partial void OnFormStatusIdChanging(int? value);
        partial void OnFormStatusIdChanged();
		
		private int? _FormStatusId;
		public int? FormStatusId { 
		    get{
		        return _FormStatusId;
		    } 
		    set{
		        this.OnFormStatusIdChanging(value);
                this.SendPropertyChanging();
                this._FormStatusId = value;
                this.SendPropertyChanged("FormStatusId");
                this.OnFormStatusIdChanged();
		    }
		}
		
        partial void OnDateUpdatedChanging(DateTime? value);
        partial void OnDateUpdatedChanged();
		
		private DateTime? _DateUpdated;
		public DateTime? DateUpdated { 
		    get{
		        return _DateUpdated;
		    } 
		    set{
		        this.OnDateUpdatedChanging(value);
                this.SendPropertyChanging();
                this._DateUpdated = value;
                this.SendPropertyChanged("DateUpdated");
                this.OnDateUpdatedChanged();
		    }
		}
		
        partial void OnBursarChanging(string value);
        partial void OnBursarChanged();
		
		private string _Bursar;
		public string Bursar { 
		    get{
		        return _Bursar;
		    } 
		    set{
		        this.OnBursarChanging(value);
                this.SendPropertyChanging();
                this._Bursar = value;
                this.SendPropertyChanged("Bursar");
                this.OnBursarChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the FormStatuses table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.FormStatus 
    /// </summary>

	public partial class FormStatus: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public FormStatus(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnFormStatusIdChanging(int value);
        partial void OnFormStatusIdChanged();
		
		private int _FormStatusId;
		public int FormStatusId { 
		    get{
		        return _FormStatusId;
		    } 
		    set{
		        this.OnFormStatusIdChanging(value);
                this.SendPropertyChanging();
                this._FormStatusId = value;
                this.SendPropertyChanged("FormStatusId");
                this.OnFormStatusIdChanged();
		    }
		}
		
        partial void OnFormStatusXChanging(string value);
        partial void OnFormStatusXChanged();
		
		private string _FormStatusX;
		public string FormStatusX { 
		    get{
		        return _FormStatusX;
		    } 
		    set{
		        this.OnFormStatusXChanging(value);
                this.SendPropertyChanging();
                this._FormStatusX = value;
                this.SendPropertyChanged("FormStatusX");
                this.OnFormStatusXChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the TempLoanInstancesMack table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.TempLoanInstancesMack 
    /// </summary>

	public partial class TempLoanInstancesMack: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public TempLoanInstancesMack(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnTermLoanInstanceIdChanging(int value);
        partial void OnTermLoanInstanceIdChanged();
		
		private int _TermLoanInstanceId;
		public int TermLoanInstanceId { 
		    get{
		        return _TermLoanInstanceId;
		    } 
		    set{
		        this.OnTermLoanInstanceIdChanging(value);
                this.SendPropertyChanging();
                this._TermLoanInstanceId = value;
                this.SendPropertyChanged("TermLoanInstanceId");
                this.OnTermLoanInstanceIdChanged();
		    }
		}
		
        partial void OnTermChanging(string value);
        partial void OnTermChanged();
		
		private string _Term;
		public string Term { 
		    get{
		        return _Term;
		    } 
		    set{
		        this.OnTermChanging(value);
                this.SendPropertyChanging();
                this._Term = value;
                this.SendPropertyChanged("Term");
                this.OnTermChanged();
		    }
		}
		
        partial void OnLastNameChanging(string value);
        partial void OnLastNameChanged();
		
		private string _LastName;
		public string LastName { 
		    get{
		        return _LastName;
		    } 
		    set{
		        this.OnLastNameChanging(value);
                this.SendPropertyChanging();
                this._LastName = value;
                this.SendPropertyChanged("LastName");
                this.OnLastNameChanged();
		    }
		}
		
        partial void OnFirstNameChanging(string value);
        partial void OnFirstNameChanged();
		
		private string _FirstName;
		public string FirstName { 
		    get{
		        return _FirstName;
		    } 
		    set{
		        this.OnFirstNameChanging(value);
                this.SendPropertyChanging();
                this._FirstName = value;
                this.SendPropertyChanged("FirstName");
                this.OnFirstNameChanged();
		    }
		}
		
        partial void OnStudentIdChanging(string value);
        partial void OnStudentIdChanged();
		
		private string _StudentId;
		public string StudentId { 
		    get{
		        return _StudentId;
		    } 
		    set{
		        this.OnStudentIdChanging(value);
                this.SendPropertyChanging();
                this._StudentId = value;
                this.SendPropertyChanged("StudentId");
                this.OnStudentIdChanged();
		    }
		}
		
        partial void OnDepartmentAccountNumberChanging(string value);
        partial void OnDepartmentAccountNumberChanged();
		
		private string _DepartmentAccountNumber;
		public string DepartmentAccountNumber { 
		    get{
		        return _DepartmentAccountNumber;
		    } 
		    set{
		        this.OnDepartmentAccountNumberChanging(value);
                this.SendPropertyChanging();
                this._DepartmentAccountNumber = value;
                this.SendPropertyChanged("DepartmentAccountNumber");
                this.OnDepartmentAccountNumberChanged();
		    }
		}
		
        partial void OnTotalAmountFinancedChanging(decimal value);
        partial void OnTotalAmountFinancedChanged();
		
		private decimal _TotalAmountFinanced;
		public decimal TotalAmountFinanced { 
		    get{
		        return _TotalAmountFinanced;
		    } 
		    set{
		        this.OnTotalAmountFinancedChanging(value);
                this.SendPropertyChanging();
                this._TotalAmountFinanced = value;
                this.SendPropertyChanged("TotalAmountFinanced");
                this.OnTotalAmountFinancedChanged();
		    }
		}
		
        partial void OnTotalFinanceChargesChanging(decimal value);
        partial void OnTotalFinanceChargesChanged();
		
		private decimal _TotalFinanceCharges;
		public decimal TotalFinanceCharges { 
		    get{
		        return _TotalFinanceCharges;
		    } 
		    set{
		        this.OnTotalFinanceChargesChanging(value);
                this.SendPropertyChanging();
                this._TotalFinanceCharges = value;
                this.SendPropertyChanged("TotalFinanceCharges");
                this.OnTotalFinanceChargesChanged();
		    }
		}
		
        partial void OnTotalOfPaymentsChanging(decimal value);
        partial void OnTotalOfPaymentsChanged();
		
		private decimal _TotalOfPayments;
		public decimal TotalOfPayments { 
		    get{
		        return _TotalOfPayments;
		    } 
		    set{
		        this.OnTotalOfPaymentsChanging(value);
                this.SendPropertyChanging();
                this._TotalOfPayments = value;
                this.SendPropertyChanged("TotalOfPayments");
                this.OnTotalOfPaymentsChanged();
		    }
		}
		
        partial void OnAPRChanging(decimal value);
        partial void OnAPRChanged();
		
		private decimal _APR;
		public decimal APR { 
		    get{
		        return _APR;
		    } 
		    set{
		        this.OnAPRChanging(value);
                this.SendPropertyChanging();
                this._APR = value;
                this.SendPropertyChanged("APR");
                this.OnAPRChanged();
		    }
		}
		
        partial void OnDueIn30DaysDateChanging(DateTime value);
        partial void OnDueIn30DaysDateChanged();
		
		private DateTime _DueIn30DaysDate;
		public DateTime DueIn30DaysDate { 
		    get{
		        return _DueIn30DaysDate;
		    } 
		    set{
		        this.OnDueIn30DaysDateChanging(value);
                this.SendPropertyChanging();
                this._DueIn30DaysDate = value;
                this.SendPropertyChanged("DueIn30DaysDate");
                this.OnDueIn30DaysDateChanged();
		    }
		}
		
        partial void OnRequesterNameChanging(string value);
        partial void OnRequesterNameChanged();
		
		private string _RequesterName;
		public string RequesterName { 
		    get{
		        return _RequesterName;
		    } 
		    set{
		        this.OnRequesterNameChanging(value);
                this.SendPropertyChanging();
                this._RequesterName = value;
                this.SendPropertyChanged("RequesterName");
                this.OnRequesterNameChanged();
		    }
		}
		
        partial void OnDateSubmittedChanging(DateTime? value);
        partial void OnDateSubmittedChanged();
		
		private DateTime? _DateSubmitted;
		public DateTime? DateSubmitted { 
		    get{
		        return _DateSubmitted;
		    } 
		    set{
		        this.OnDateSubmittedChanging(value);
                this.SendPropertyChanging();
                this._DateSubmitted = value;
                this.SendPropertyChanged("DateSubmitted");
                this.OnDateSubmittedChanged();
		    }
		}
		
        partial void OnInterestFormulaChanging(decimal value);
        partial void OnInterestFormulaChanged();
		
		private decimal _InterestFormula;
		public decimal InterestFormula { 
		    get{
		        return _InterestFormula;
		    } 
		    set{
		        this.OnInterestFormulaChanging(value);
                this.SendPropertyChanging();
                this._InterestFormula = value;
                this.SendPropertyChanged("InterestFormula");
                this.OnInterestFormulaChanged();
		    }
		}
		
        partial void OnApproverNameChanging(string value);
        partial void OnApproverNameChanged();
		
		private string _ApproverName;
		public string ApproverName { 
		    get{
		        return _ApproverName;
		    } 
		    set{
		        this.OnApproverNameChanging(value);
                this.SendPropertyChanging();
                this._ApproverName = value;
                this.SendPropertyChanged("ApproverName");
                this.OnApproverNameChanged();
		    }
		}
		
        partial void OnApproverPhoneChanging(string value);
        partial void OnApproverPhoneChanged();
		
		private string _ApproverPhone;
		public string ApproverPhone { 
		    get{
		        return _ApproverPhone;
		    } 
		    set{
		        this.OnApproverPhoneChanging(value);
                this.SendPropertyChanging();
                this._ApproverPhone = value;
                this.SendPropertyChanged("ApproverPhone");
                this.OnApproverPhoneChanged();
		    }
		}
		
        partial void OnInterestFeeChanging(decimal value);
        partial void OnInterestFeeChanged();
		
		private decimal _InterestFee;
		public decimal InterestFee { 
		    get{
		        return _InterestFee;
		    } 
		    set{
		        this.OnInterestFeeChanging(value);
                this.SendPropertyChanging();
                this._InterestFee = value;
                this.SendPropertyChanged("InterestFee");
                this.OnInterestFeeChanged();
		    }
		}
		
        partial void OnLoanAmountChanging(decimal value);
        partial void OnLoanAmountChanged();
		
		private decimal _LoanAmount;
		public decimal LoanAmount { 
		    get{
		        return _LoanAmount;
		    } 
		    set{
		        this.OnLoanAmountChanging(value);
                this.SendPropertyChanging();
                this._LoanAmount = value;
                this.SendPropertyChanged("LoanAmount");
                this.OnLoanAmountChanged();
		    }
		}
		
        partial void OnAppFeeChanging(decimal value);
        partial void OnAppFeeChanged();
		
		private decimal _AppFee;
		public decimal AppFee { 
		    get{
		        return _AppFee;
		    } 
		    set{
		        this.OnAppFeeChanging(value);
                this.SendPropertyChanging();
                this._AppFee = value;
                this.SendPropertyChanged("AppFee");
                this.OnAppFeeChanged();
		    }
		}
		
        partial void OnInterestRateChanging(decimal value);
        partial void OnInterestRateChanged();
		
		private decimal _InterestRate;
		public decimal InterestRate { 
		    get{
		        return _InterestRate;
		    } 
		    set{
		        this.OnInterestRateChanging(value);
                this.SendPropertyChanging();
                this._InterestRate = value;
                this.SendPropertyChanged("InterestRate");
                this.OnInterestRateChanged();
		    }
		}
		
        partial void OnFormStatusIdChanging(int? value);
        partial void OnFormStatusIdChanged();
		
		private int? _FormStatusId;
		public int? FormStatusId { 
		    get{
		        return _FormStatusId;
		    } 
		    set{
		        this.OnFormStatusIdChanging(value);
                this.SendPropertyChanging();
                this._FormStatusId = value;
                this.SendPropertyChanged("FormStatusId");
                this.OnFormStatusIdChanged();
		    }
		}
		
        partial void OnDateUpdatedChanging(DateTime? value);
        partial void OnDateUpdatedChanged();
		
		private DateTime? _DateUpdated;
		public DateTime? DateUpdated { 
		    get{
		        return _DateUpdated;
		    } 
		    set{
		        this.OnDateUpdatedChanging(value);
                this.SendPropertyChanging();
                this._DateUpdated = value;
                this.SendPropertyChanged("DateUpdated");
                this.OnDateUpdatedChanged();
		    }
		}
		
        partial void OnBursarChanging(string value);
        partial void OnBursarChanged();
		
		private string _Bursar;
		public string Bursar { 
		    get{
		        return _Bursar;
		    } 
		    set{
		        this.OnBursarChanging(value);
                this.SendPropertyChanging();
                this._Bursar = value;
                this.SendPropertyChanged("Bursar");
                this.OnBursarChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the SystemVariables table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.SystemVariable 
    /// </summary>

	public partial class SystemVariable: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public SystemVariable(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnSystemVariablesIdChanging(int value);
        partial void OnSystemVariablesIdChanged();
		
		private int _SystemVariablesId;
		public int SystemVariablesId { 
		    get{
		        return _SystemVariablesId;
		    } 
		    set{
		        this.OnSystemVariablesIdChanging(value);
                this.SendPropertyChanging();
                this._SystemVariablesId = value;
                this.SendPropertyChanged("SystemVariablesId");
                this.OnSystemVariablesIdChanged();
		    }
		}
		
        partial void OnInterestRateChanging(decimal value);
        partial void OnInterestRateChanged();
		
		private decimal _InterestRate;
		public decimal InterestRate { 
		    get{
		        return _InterestRate;
		    } 
		    set{
		        this.OnInterestRateChanging(value);
                this.SendPropertyChanging();
                this._InterestRate = value;
                this.SendPropertyChanged("InterestRate");
                this.OnInterestRateChanged();
		    }
		}
		
        partial void OnAppFeeChanging(decimal value);
        partial void OnAppFeeChanged();
		
		private decimal _AppFee;
		public decimal AppFee { 
		    get{
		        return _AppFee;
		    } 
		    set{
		        this.OnAppFeeChanging(value);
                this.SendPropertyChanging();
                this._AppFee = value;
                this.SendPropertyChanged("AppFee");
                this.OnAppFeeChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
    
    
    /// <summary>
    /// A class which represents the MoneyPool table in the TempLoan Database.
    /// This class is queryable through TempLoanDB.MoneyPool 
    /// </summary>

	public partial class MoneyPool: INotifyPropertyChanging, INotifyPropertyChanged
	{
        partial void OnLoaded();
        partial void OnValidate(System.Data.Linq.ChangeAction action);
        partial void OnCreated();
	    
	    public MoneyPool(){
	        OnCreated();
	    }
	    
	    #region Properties
	    
        partial void OnMoneyPoolIdChanging(int value);
        partial void OnMoneyPoolIdChanged();
		
		private int _MoneyPoolId;
		public int MoneyPoolId { 
		    get{
		        return _MoneyPoolId;
		    } 
		    set{
		        this.OnMoneyPoolIdChanging(value);
                this.SendPropertyChanging();
                this._MoneyPoolId = value;
                this.SendPropertyChanged("MoneyPoolId");
                this.OnMoneyPoolIdChanged();
		    }
		}
		
        partial void OnMoneyAddedChanging(decimal value);
        partial void OnMoneyAddedChanged();
		
		private decimal _MoneyAdded;
		public decimal MoneyAdded { 
		    get{
		        return _MoneyAdded;
		    } 
		    set{
		        this.OnMoneyAddedChanging(value);
                this.SendPropertyChanging();
                this._MoneyAdded = value;
                this.SendPropertyChanged("MoneyAdded");
                this.OnMoneyAddedChanged();
		    }
		}
		
        partial void OnDateOfTransactionChanging(DateTime value);
        partial void OnDateOfTransactionChanged();
		
		private DateTime _DateOfTransaction;
		public DateTime DateOfTransaction { 
		    get{
		        return _DateOfTransaction;
		    } 
		    set{
		        this.OnDateOfTransactionChanging(value);
                this.SendPropertyChanging();
                this._DateOfTransaction = value;
                this.SendPropertyChanged("DateOfTransaction");
                this.OnDateOfTransactionChanged();
		    }
		}
		

        #endregion

        #region Foreign Keys
        #endregion


        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void SendPropertyChanging()
        {
            var handler = PropertyChanging;
            if (handler != null)
               handler(this, emptyChangingEventArgs);
        }

        protected virtual void SendPropertyChanged(String propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

	}
	
}