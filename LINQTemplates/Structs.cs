


using System;
using SubSonic.Schema;
using System.Collections.Generic;
using SubSonic.DataProviders;
using System.Data;

namespace TempLoan.Data {
	
        /// <summary>
        /// Table: vwMoneyTotal
        /// Primary Key: 
        /// </summary>

        public class vwMoneyTotalTable: DatabaseTable {
            
            public vwMoneyTotalTable(IDataProvider provider):base("vwMoneyTotal",provider){
                ClassName = "vwMoneyTotal";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("MoneyPoolTotal", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn MoneyPoolTotal{
                get{
                    return this.GetColumn("MoneyPoolTotal");
                }
            }
            				
   			public static string MoneyPoolTotalColumn{
			      get{
        			return "MoneyPoolTotal";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: TempLoanInstances_OLD
        /// Primary Key: TermLoanInstanceId
        /// </summary>

        public class TempLoanInstances_OLDTable: DatabaseTable {
            
            public TempLoanInstances_OLDTable(IDataProvider provider):base("TempLoanInstances_OLD",provider){
                ClassName = "TempLoanInstances_OLD";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("TermLoanInstanceId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Term", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("FirstName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("LastName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("StudentId", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("DepartmentAccountNumber", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("ApproverName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("ApproverPhone", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("InterestFee", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("LoanAmount", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("AppFee", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TotalAmountFinanced", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("InterestRate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("InterestFormula", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TotalOfPayments", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TotalFinanceCharges", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("APR", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("DueIn30DaysDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn TermLoanInstanceId{
                get{
                    return this.GetColumn("TermLoanInstanceId");
                }
            }
            				
   			public static string TermLoanInstanceIdColumn{
			      get{
        			return "TermLoanInstanceId";
      			}
		    }
           
            public IColumn Term{
                get{
                    return this.GetColumn("Term");
                }
            }
            				
   			public static string TermColumn{
			      get{
        			return "Term";
      			}
		    }
           
            public IColumn FirstName{
                get{
                    return this.GetColumn("FirstName");
                }
            }
            				
   			public static string FirstNameColumn{
			      get{
        			return "FirstName";
      			}
		    }
           
            public IColumn LastName{
                get{
                    return this.GetColumn("LastName");
                }
            }
            				
   			public static string LastNameColumn{
			      get{
        			return "LastName";
      			}
		    }
           
            public IColumn StudentId{
                get{
                    return this.GetColumn("StudentId");
                }
            }
            				
   			public static string StudentIdColumn{
			      get{
        			return "StudentId";
      			}
		    }
           
            public IColumn DepartmentAccountNumber{
                get{
                    return this.GetColumn("DepartmentAccountNumber");
                }
            }
            				
   			public static string DepartmentAccountNumberColumn{
			      get{
        			return "DepartmentAccountNumber";
      			}
		    }
           
            public IColumn ApproverName{
                get{
                    return this.GetColumn("ApproverName");
                }
            }
            				
   			public static string ApproverNameColumn{
			      get{
        			return "ApproverName";
      			}
		    }
           
            public IColumn ApproverPhone{
                get{
                    return this.GetColumn("ApproverPhone");
                }
            }
            				
   			public static string ApproverPhoneColumn{
			      get{
        			return "ApproverPhone";
      			}
		    }
           
            public IColumn InterestFee{
                get{
                    return this.GetColumn("InterestFee");
                }
            }
            				
   			public static string InterestFeeColumn{
			      get{
        			return "InterestFee";
      			}
		    }
           
            public IColumn LoanAmount{
                get{
                    return this.GetColumn("LoanAmount");
                }
            }
            				
   			public static string LoanAmountColumn{
			      get{
        			return "LoanAmount";
      			}
		    }
           
            public IColumn AppFee{
                get{
                    return this.GetColumn("AppFee");
                }
            }
            				
   			public static string AppFeeColumn{
			      get{
        			return "AppFee";
      			}
		    }
           
            public IColumn TotalAmountFinanced{
                get{
                    return this.GetColumn("TotalAmountFinanced");
                }
            }
            				
   			public static string TotalAmountFinancedColumn{
			      get{
        			return "TotalAmountFinanced";
      			}
		    }
           
            public IColumn InterestRate{
                get{
                    return this.GetColumn("InterestRate");
                }
            }
            				
   			public static string InterestRateColumn{
			      get{
        			return "InterestRate";
      			}
		    }
           
            public IColumn InterestFormula{
                get{
                    return this.GetColumn("InterestFormula");
                }
            }
            				
   			public static string InterestFormulaColumn{
			      get{
        			return "InterestFormula";
      			}
		    }
           
            public IColumn TotalOfPayments{
                get{
                    return this.GetColumn("TotalOfPayments");
                }
            }
            				
   			public static string TotalOfPaymentsColumn{
			      get{
        			return "TotalOfPayments";
      			}
		    }
           
            public IColumn TotalFinanceCharges{
                get{
                    return this.GetColumn("TotalFinanceCharges");
                }
            }
            				
   			public static string TotalFinanceChargesColumn{
			      get{
        			return "TotalFinanceCharges";
      			}
		    }
           
            public IColumn APR{
                get{
                    return this.GetColumn("APR");
                }
            }
            				
   			public static string APRColumn{
			      get{
        			return "APR";
      			}
		    }
           
            public IColumn DueIn30DaysDate{
                get{
                    return this.GetColumn("DueIn30DaysDate");
                }
            }
            				
   			public static string DueIn30DaysDateColumn{
			      get{
        			return "DueIn30DaysDate";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: vwMoneyUsed
        /// Primary Key: 
        /// </summary>

        public class vwMoneyUsedTable: DatabaseTable {
            
            public vwMoneyUsedTable(IDataProvider provider):base("vwMoneyUsed",provider){
                ClassName = "vwMoneyUsed";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("TotalAmountUsed", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn TotalAmountUsed{
                get{
                    return this.GetColumn("TotalAmountUsed");
                }
            }
            				
   			public static string TotalAmountUsedColumn{
			      get{
        			return "TotalAmountUsed";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: AvailableTerms
        /// Primary Key: AvailableTermId
        /// </summary>

        public class AvailableTermsTable: DatabaseTable {
            
            public AvailableTermsTable(IDataProvider provider):base("AvailableTerms",provider){
                ClassName = "AvailableTerm";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("AvailableTermId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Term", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("IsActive", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn AvailableTermId{
                get{
                    return this.GetColumn("AvailableTermId");
                }
            }
            				
   			public static string AvailableTermIdColumn{
			      get{
        			return "AvailableTermId";
      			}
		    }
           
            public IColumn Term{
                get{
                    return this.GetColumn("Term");
                }
            }
            				
   			public static string TermColumn{
			      get{
        			return "Term";
      			}
		    }
           
            public IColumn IsActive{
                get{
                    return this.GetColumn("IsActive");
                }
            }
            				
   			public static string IsActiveColumn{
			      get{
        			return "IsActive";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: MoneyRemoved
        /// Primary Key: MoneyRemovedId
        /// </summary>

        public class MoneyRemovedTable: DatabaseTable {
            
            public MoneyRemovedTable(IDataProvider provider):base("MoneyRemoved",provider){
                ClassName = "MoneyRemoved";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("MoneyRemovedId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TempLoadInstanceId", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("DateOfVerification", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn MoneyRemovedId{
                get{
                    return this.GetColumn("MoneyRemovedId");
                }
            }
            				
   			public static string MoneyRemovedIdColumn{
			      get{
        			return "MoneyRemovedId";
      			}
		    }
           
            public IColumn TempLoadInstanceId{
                get{
                    return this.GetColumn("TempLoadInstanceId");
                }
            }
            				
   			public static string TempLoadInstanceIdColumn{
			      get{
        			return "TempLoadInstanceId";
      			}
		    }
           
            public IColumn DateOfVerification{
                get{
                    return this.GetColumn("DateOfVerification");
                }
            }
            				
   			public static string DateOfVerificationColumn{
			      get{
        			return "DateOfVerification";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: DepartmentAccounts
        /// Primary Key: DepartmentAccountId
        /// </summary>

        public class DepartmentAccountsTable: DatabaseTable {
            
            public DepartmentAccountsTable(IDataProvider provider):base("DepartmentAccounts",provider){
                ClassName = "DepartmentAccount";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("DepartmentAccountId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("AccountNumber", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 10
                });

                Columns.Add(new DatabaseColumn("AccountName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 100
                });

                Columns.Add(new DatabaseColumn("InterestRate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn DepartmentAccountId{
                get{
                    return this.GetColumn("DepartmentAccountId");
                }
            }
            				
   			public static string DepartmentAccountIdColumn{
			      get{
        			return "DepartmentAccountId";
      			}
		    }
           
            public IColumn AccountNumber{
                get{
                    return this.GetColumn("AccountNumber");
                }
            }
            				
   			public static string AccountNumberColumn{
			      get{
        			return "AccountNumber";
      			}
		    }
           
            public IColumn AccountName{
                get{
                    return this.GetColumn("AccountName");
                }
            }
            				
   			public static string AccountNameColumn{
			      get{
        			return "AccountName";
      			}
		    }
           
            public IColumn InterestRate{
                get{
                    return this.GetColumn("InterestRate");
                }
            }
            				
   			public static string InterestRateColumn{
			      get{
        			return "InterestRate";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: AcctsImported
        /// Primary Key: 
        /// </summary>

        public class AcctsImportedTable: DatabaseTable {
            
            public AcctsImportedTable(IDataProvider provider):base("AcctsImported",provider){
                ClassName = "AcctsImported";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("AccountNumber", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Double,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("AccountName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 255
                });

                Columns.Add(new DatabaseColumn("InterestRate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Double,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn AccountNumber{
                get{
                    return this.GetColumn("AccountNumber");
                }
            }
            				
   			public static string AccountNumberColumn{
			      get{
        			return "AccountNumber";
      			}
		    }
           
            public IColumn AccountName{
                get{
                    return this.GetColumn("AccountName");
                }
            }
            				
   			public static string AccountNameColumn{
			      get{
        			return "AccountName";
      			}
		    }
           
            public IColumn InterestRate{
                get{
                    return this.GetColumn("InterestRate");
                }
            }
            				
   			public static string InterestRateColumn{
			      get{
        			return "InterestRate";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: TempLoanUsers
        /// Primary Key: TempLoanUserId
        /// </summary>

        public class TempLoanUsersTable: DatabaseTable {
            
            public TempLoanUsersTable(IDataProvider provider):base("TempLoanUsers",provider){
                ClassName = "TempLoanUser";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("TempLoanUserId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("WebAuthId", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.String,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("NameForForm", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("PhoneForForm", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 20
                });

                Columns.Add(new DatabaseColumn("UserRole", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("IsActive", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Boolean,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn TempLoanUserId{
                get{
                    return this.GetColumn("TempLoanUserId");
                }
            }
            				
   			public static string TempLoanUserIdColumn{
			      get{
        			return "TempLoanUserId";
      			}
		    }
           
            public IColumn WebAuthId{
                get{
                    return this.GetColumn("WebAuthId");
                }
            }
            				
   			public static string WebAuthIdColumn{
			      get{
        			return "WebAuthId";
      			}
		    }
           
            public IColumn NameForForm{
                get{
                    return this.GetColumn("NameForForm");
                }
            }
            				
   			public static string NameForFormColumn{
			      get{
        			return "NameForForm";
      			}
		    }
           
            public IColumn PhoneForForm{
                get{
                    return this.GetColumn("PhoneForForm");
                }
            }
            				
   			public static string PhoneForFormColumn{
			      get{
        			return "PhoneForForm";
      			}
		    }
           
            public IColumn UserRole{
                get{
                    return this.GetColumn("UserRole");
                }
            }
            				
   			public static string UserRoleColumn{
			      get{
        			return "UserRole";
      			}
		    }
           
            public IColumn IsActive{
                get{
                    return this.GetColumn("IsActive");
                }
            }
            				
   			public static string IsActiveColumn{
			      get{
        			return "IsActive";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: TempLoanInstances
        /// Primary Key: TermLoanInstanceId
        /// </summary>

        public class TempLoanInstancesTable: DatabaseTable {
            
            public TempLoanInstancesTable(IDataProvider provider):base("TempLoanInstances",provider){
                ClassName = "TempLoanInstance";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("TermLoanInstanceId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Term", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("LastName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("FirstName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("StudentId", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("DepartmentAccountNumber", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("TotalAmountFinanced", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TotalFinanceCharges", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TotalOfPayments", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("APR", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("DueIn30DaysDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("RequesterName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("DateSubmitted", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("InterestFormula", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("ApproverName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("ApproverPhone", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("InterestFee", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("LoanAmount", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("AppFee", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("InterestRate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("FormStatusId", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("DateUpdated", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Bursar", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });
                    
                
                
            }
            
            public IColumn TermLoanInstanceId{
                get{
                    return this.GetColumn("TermLoanInstanceId");
                }
            }
            				
   			public static string TermLoanInstanceIdColumn{
			      get{
        			return "TermLoanInstanceId";
      			}
		    }
           
            public IColumn Term{
                get{
                    return this.GetColumn("Term");
                }
            }
            				
   			public static string TermColumn{
			      get{
        			return "Term";
      			}
		    }
           
            public IColumn LastName{
                get{
                    return this.GetColumn("LastName");
                }
            }
            				
   			public static string LastNameColumn{
			      get{
        			return "LastName";
      			}
		    }
           
            public IColumn FirstName{
                get{
                    return this.GetColumn("FirstName");
                }
            }
            				
   			public static string FirstNameColumn{
			      get{
        			return "FirstName";
      			}
		    }
           
            public IColumn StudentId{
                get{
                    return this.GetColumn("StudentId");
                }
            }
            				
   			public static string StudentIdColumn{
			      get{
        			return "StudentId";
      			}
		    }
           
            public IColumn DepartmentAccountNumber{
                get{
                    return this.GetColumn("DepartmentAccountNumber");
                }
            }
            				
   			public static string DepartmentAccountNumberColumn{
			      get{
        			return "DepartmentAccountNumber";
      			}
		    }
           
            public IColumn TotalAmountFinanced{
                get{
                    return this.GetColumn("TotalAmountFinanced");
                }
            }
            				
   			public static string TotalAmountFinancedColumn{
			      get{
        			return "TotalAmountFinanced";
      			}
		    }
           
            public IColumn TotalFinanceCharges{
                get{
                    return this.GetColumn("TotalFinanceCharges");
                }
            }
            				
   			public static string TotalFinanceChargesColumn{
			      get{
        			return "TotalFinanceCharges";
      			}
		    }
           
            public IColumn TotalOfPayments{
                get{
                    return this.GetColumn("TotalOfPayments");
                }
            }
            				
   			public static string TotalOfPaymentsColumn{
			      get{
        			return "TotalOfPayments";
      			}
		    }
           
            public IColumn APR{
                get{
                    return this.GetColumn("APR");
                }
            }
            				
   			public static string APRColumn{
			      get{
        			return "APR";
      			}
		    }
           
            public IColumn DueIn30DaysDate{
                get{
                    return this.GetColumn("DueIn30DaysDate");
                }
            }
            				
   			public static string DueIn30DaysDateColumn{
			      get{
        			return "DueIn30DaysDate";
      			}
		    }
           
            public IColumn RequesterName{
                get{
                    return this.GetColumn("RequesterName");
                }
            }
            				
   			public static string RequesterNameColumn{
			      get{
        			return "RequesterName";
      			}
		    }
           
            public IColumn DateSubmitted{
                get{
                    return this.GetColumn("DateSubmitted");
                }
            }
            				
   			public static string DateSubmittedColumn{
			      get{
        			return "DateSubmitted";
      			}
		    }
           
            public IColumn InterestFormula{
                get{
                    return this.GetColumn("InterestFormula");
                }
            }
            				
   			public static string InterestFormulaColumn{
			      get{
        			return "InterestFormula";
      			}
		    }
           
            public IColumn ApproverName{
                get{
                    return this.GetColumn("ApproverName");
                }
            }
            				
   			public static string ApproverNameColumn{
			      get{
        			return "ApproverName";
      			}
		    }
           
            public IColumn ApproverPhone{
                get{
                    return this.GetColumn("ApproverPhone");
                }
            }
            				
   			public static string ApproverPhoneColumn{
			      get{
        			return "ApproverPhone";
      			}
		    }
           
            public IColumn InterestFee{
                get{
                    return this.GetColumn("InterestFee");
                }
            }
            				
   			public static string InterestFeeColumn{
			      get{
        			return "InterestFee";
      			}
		    }
           
            public IColumn LoanAmount{
                get{
                    return this.GetColumn("LoanAmount");
                }
            }
            				
   			public static string LoanAmountColumn{
			      get{
        			return "LoanAmount";
      			}
		    }
           
            public IColumn AppFee{
                get{
                    return this.GetColumn("AppFee");
                }
            }
            				
   			public static string AppFeeColumn{
			      get{
        			return "AppFee";
      			}
		    }
           
            public IColumn InterestRate{
                get{
                    return this.GetColumn("InterestRate");
                }
            }
            				
   			public static string InterestRateColumn{
			      get{
        			return "InterestRate";
      			}
		    }
           
            public IColumn FormStatusId{
                get{
                    return this.GetColumn("FormStatusId");
                }
            }
            				
   			public static string FormStatusIdColumn{
			      get{
        			return "FormStatusId";
      			}
		    }
           
            public IColumn DateUpdated{
                get{
                    return this.GetColumn("DateUpdated");
                }
            }
            				
   			public static string DateUpdatedColumn{
			      get{
        			return "DateUpdated";
      			}
		    }
           
            public IColumn Bursar{
                get{
                    return this.GetColumn("Bursar");
                }
            }
            				
   			public static string BursarColumn{
			      get{
        			return "Bursar";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: FormStatuses
        /// Primary Key: FormStatusId
        /// </summary>

        public class FormStatusesTable: DatabaseTable {
            
            public FormStatusesTable(IDataProvider provider):base("FormStatuses",provider){
                ClassName = "FormStatus";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("FormStatusId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("FormStatus", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });
                    
                
                
            }
            
            public IColumn FormStatusId{
                get{
                    return this.GetColumn("FormStatusId");
                }
            }
            				
   			public static string FormStatusIdColumn{
			      get{
        			return "FormStatusId";
      			}
		    }
           
            public IColumn FormStatus{
                get{
                    return this.GetColumn("FormStatus");
                }
            }
            				
   			public static string FormStatusColumn{
			      get{
        			return "FormStatus";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: TempLoanInstancesMack
        /// Primary Key: 
        /// </summary>

        public class TempLoanInstancesMackTable: DatabaseTable {
            
            public TempLoanInstancesMackTable(IDataProvider provider):base("TempLoanInstancesMack",provider){
                ClassName = "TempLoanInstancesMack";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("TermLoanInstanceId", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Term", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("LastName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("FirstName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("StudentId", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("DepartmentAccountNumber", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("TotalAmountFinanced", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TotalFinanceCharges", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("TotalOfPayments", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("APR", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("DueIn30DaysDate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("RequesterName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("DateSubmitted", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("InterestFormula", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("ApproverName", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("ApproverPhone", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });

                Columns.Add(new DatabaseColumn("InterestFee", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("LoanAmount", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("AppFee", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("InterestRate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("FormStatusId", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Int32,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("DateUpdated", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("Bursar", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.AnsiString,
	                IsNullable = true,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 50
                });
                    
                
                
            }
            
            public IColumn TermLoanInstanceId{
                get{
                    return this.GetColumn("TermLoanInstanceId");
                }
            }
            				
   			public static string TermLoanInstanceIdColumn{
			      get{
        			return "TermLoanInstanceId";
      			}
		    }
           
            public IColumn Term{
                get{
                    return this.GetColumn("Term");
                }
            }
            				
   			public static string TermColumn{
			      get{
        			return "Term";
      			}
		    }
           
            public IColumn LastName{
                get{
                    return this.GetColumn("LastName");
                }
            }
            				
   			public static string LastNameColumn{
			      get{
        			return "LastName";
      			}
		    }
           
            public IColumn FirstName{
                get{
                    return this.GetColumn("FirstName");
                }
            }
            				
   			public static string FirstNameColumn{
			      get{
        			return "FirstName";
      			}
		    }
           
            public IColumn StudentId{
                get{
                    return this.GetColumn("StudentId");
                }
            }
            				
   			public static string StudentIdColumn{
			      get{
        			return "StudentId";
      			}
		    }
           
            public IColumn DepartmentAccountNumber{
                get{
                    return this.GetColumn("DepartmentAccountNumber");
                }
            }
            				
   			public static string DepartmentAccountNumberColumn{
			      get{
        			return "DepartmentAccountNumber";
      			}
		    }
           
            public IColumn TotalAmountFinanced{
                get{
                    return this.GetColumn("TotalAmountFinanced");
                }
            }
            				
   			public static string TotalAmountFinancedColumn{
			      get{
        			return "TotalAmountFinanced";
      			}
		    }
           
            public IColumn TotalFinanceCharges{
                get{
                    return this.GetColumn("TotalFinanceCharges");
                }
            }
            				
   			public static string TotalFinanceChargesColumn{
			      get{
        			return "TotalFinanceCharges";
      			}
		    }
           
            public IColumn TotalOfPayments{
                get{
                    return this.GetColumn("TotalOfPayments");
                }
            }
            				
   			public static string TotalOfPaymentsColumn{
			      get{
        			return "TotalOfPayments";
      			}
		    }
           
            public IColumn APR{
                get{
                    return this.GetColumn("APR");
                }
            }
            				
   			public static string APRColumn{
			      get{
        			return "APR";
      			}
		    }
           
            public IColumn DueIn30DaysDate{
                get{
                    return this.GetColumn("DueIn30DaysDate");
                }
            }
            				
   			public static string DueIn30DaysDateColumn{
			      get{
        			return "DueIn30DaysDate";
      			}
		    }
           
            public IColumn RequesterName{
                get{
                    return this.GetColumn("RequesterName");
                }
            }
            				
   			public static string RequesterNameColumn{
			      get{
        			return "RequesterName";
      			}
		    }
           
            public IColumn DateSubmitted{
                get{
                    return this.GetColumn("DateSubmitted");
                }
            }
            				
   			public static string DateSubmittedColumn{
			      get{
        			return "DateSubmitted";
      			}
		    }
           
            public IColumn InterestFormula{
                get{
                    return this.GetColumn("InterestFormula");
                }
            }
            				
   			public static string InterestFormulaColumn{
			      get{
        			return "InterestFormula";
      			}
		    }
           
            public IColumn ApproverName{
                get{
                    return this.GetColumn("ApproverName");
                }
            }
            				
   			public static string ApproverNameColumn{
			      get{
        			return "ApproverName";
      			}
		    }
           
            public IColumn ApproverPhone{
                get{
                    return this.GetColumn("ApproverPhone");
                }
            }
            				
   			public static string ApproverPhoneColumn{
			      get{
        			return "ApproverPhone";
      			}
		    }
           
            public IColumn InterestFee{
                get{
                    return this.GetColumn("InterestFee");
                }
            }
            				
   			public static string InterestFeeColumn{
			      get{
        			return "InterestFee";
      			}
		    }
           
            public IColumn LoanAmount{
                get{
                    return this.GetColumn("LoanAmount");
                }
            }
            				
   			public static string LoanAmountColumn{
			      get{
        			return "LoanAmount";
      			}
		    }
           
            public IColumn AppFee{
                get{
                    return this.GetColumn("AppFee");
                }
            }
            				
   			public static string AppFeeColumn{
			      get{
        			return "AppFee";
      			}
		    }
           
            public IColumn InterestRate{
                get{
                    return this.GetColumn("InterestRate");
                }
            }
            				
   			public static string InterestRateColumn{
			      get{
        			return "InterestRate";
      			}
		    }
           
            public IColumn FormStatusId{
                get{
                    return this.GetColumn("FormStatusId");
                }
            }
            				
   			public static string FormStatusIdColumn{
			      get{
        			return "FormStatusId";
      			}
		    }
           
            public IColumn DateUpdated{
                get{
                    return this.GetColumn("DateUpdated");
                }
            }
            				
   			public static string DateUpdatedColumn{
			      get{
        			return "DateUpdated";
      			}
		    }
           
            public IColumn Bursar{
                get{
                    return this.GetColumn("Bursar");
                }
            }
            				
   			public static string BursarColumn{
			      get{
        			return "Bursar";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: SystemVariables
        /// Primary Key: SystemVariablesId
        /// </summary>

        public class SystemVariablesTable: DatabaseTable {
            
            public SystemVariablesTable(IDataProvider provider):base("SystemVariables",provider){
                ClassName = "SystemVariable";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("SystemVariablesId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("InterestRate", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("AppFee", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn SystemVariablesId{
                get{
                    return this.GetColumn("SystemVariablesId");
                }
            }
            				
   			public static string SystemVariablesIdColumn{
			      get{
        			return "SystemVariablesId";
      			}
		    }
           
            public IColumn InterestRate{
                get{
                    return this.GetColumn("InterestRate");
                }
            }
            				
   			public static string InterestRateColumn{
			      get{
        			return "InterestRate";
      			}
		    }
           
            public IColumn AppFee{
                get{
                    return this.GetColumn("AppFee");
                }
            }
            				
   			public static string AppFeeColumn{
			      get{
        			return "AppFee";
      			}
		    }
           
                    
        }
        
        /// <summary>
        /// Table: MoneyPool
        /// Primary Key: MoneyPoolId
        /// </summary>

        public class MoneyPoolTable: DatabaseTable {
            
            public MoneyPoolTable(IDataProvider provider):base("MoneyPool",provider){
                ClassName = "MoneyPool";
                SchemaName = "dbo";
                

                Columns.Add(new DatabaseColumn("MoneyPoolId", this)
                {
	                IsPrimaryKey = true,
	                DataType = DbType.Int32,
	                IsNullable = false,
	                AutoIncrement = true,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("MoneyAdded", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.Decimal,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });

                Columns.Add(new DatabaseColumn("DateOfTransaction", this)
                {
	                IsPrimaryKey = false,
	                DataType = DbType.DateTime,
	                IsNullable = false,
	                AutoIncrement = false,
	                IsForeignKey = false,
	                MaxLength = 0
                });
                    
                
                
            }
            
            public IColumn MoneyPoolId{
                get{
                    return this.GetColumn("MoneyPoolId");
                }
            }
            				
   			public static string MoneyPoolIdColumn{
			      get{
        			return "MoneyPoolId";
      			}
		    }
           
            public IColumn MoneyAdded{
                get{
                    return this.GetColumn("MoneyAdded");
                }
            }
            				
   			public static string MoneyAddedColumn{
			      get{
        			return "MoneyAdded";
      			}
		    }
           
            public IColumn DateOfTransaction{
                get{
                    return this.GetColumn("DateOfTransaction");
                }
            }
            				
   			public static string DateOfTransactionColumn{
			      get{
        			return "DateOfTransaction";
      			}
		    }
           
                    
        }
        
}