// ProjectApp.Test/InMemoryServicesFixture.cs
using ProjectApp.DataAccess.Memory;
using ProjectApp.DataAccess.Memory.Repositories;
using ProjectApp.Abstractions;
using ProjectApp.Services;
using ProjectApp.ServiceAbstractions;

public class InMemoryServicesFixture {
    private DataSeeder _dataSeeder;
    public IWarehouseService WarehouseService { get; }
    public IProductService ProductService { get; }
    public ICustomerService CustomerService { get; }
    public IEmployeeService EmployeeService { get; }
    public IOrderService OrderService { get; }
    public IStockLevelService StockLevelService { get; }
    public IPickingListService PickingListService { get; }
    public IAuditLogService AuditLogService { get; }

    public InMemoryServicesFixture() {
        var db = new MemoryDbContext();

        IWarehouseRepository warehouseRepo = new WarehouseRepositoryMemory(db);
        IProductRepository productRepo = new ProductRepositoryMemory(db);
        ICustomerRepository customerRepo = new CustomerRepositoryMemory(db);    
        IEmployeeRepository employeeRepo = new EmployeeRepositoryMemory(db);
        IUserRepository userRepo = new UserRepositoryMemory(db);
        IStockLevelRepository stockLevelRepo = new StockLevelRepositoryMemory(db);
        IOrderRepository orderRepo = new OrderRepositoryMemory(db);
        IOrderItemRepository orderItemRepo = new OrderItemRepositoryMemory(db);
        IPickingListRepository pickingListRepo = new PickingListRepositoryMemory(db);
        IAuditLogRepository auditLogRepo = new AuditLogRepositoryMemory(db);
        IUnitOfWork uow = new UnitOfWorkMemory(db);
        IUserContext userContext = new UserContext();
        IAuditLogService auditLogService = new AuditLogService(auditLogRepo, userRepo, uow);
        IStockLevelService stockLevelService = new StockLevelService(stockLevelRepo, warehouseRepo, productRepo, uow);


        WarehouseService = new WarehouseService(warehouseRepo, uow);
        ProductService = new ProductService(productRepo, uow);
        CustomerService = new CustomerService(customerRepo, uow);
        EmployeeService = new EmployeeService(employeeRepo, userRepo, warehouseRepo, uow);
        StockLevelService = new StockLevelService(stockLevelRepo, warehouseRepo, productRepo, uow);
        OrderService = new OrderService(orderRepo, customerRepo, productRepo, orderItemRepo, uow,auditLogService,userContext,stockLevelService);
        PickingListService = new PickingListService(pickingListRepo, orderRepo, employeeRepo, uow);
        AuditLogService = new AuditLogService(auditLogRepo, userRepo, uow);
        UserService userService = new UserService(userRepo, uow);


        _dataSeeder = new DataSeeder(WarehouseService, ProductService, CustomerService, EmployeeService, OrderService,PickingListService,StockLevelService,AuditLogService,userService);
        _dataSeeder.Seed();
    }
}