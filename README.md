# FoodOrderingSystem - .NET Clean Architecture

Hệ thống quản lý đặt món ăn (FoodOrderingSystem) được xây dựng theo mô hình Kiến trúc phân tầng (Clean Architecture / Layered Architecture), áp dụng các nguyên lý thiết kế hướng đối tượng SOLID, các Design Patterns cốt lõi và tích hợp Unit Testing với xUnit.

## Cấu trúc Solution

Solution được chia thành 5 tầng độc lập nhằm tách biệt rõ ràng các mối quan tâm (Separation of Concerns):

* FoodOrdering.Domain: Chứa các Entity cốt lõi, Enum và quy tắc nghiệp vụ.
* FoodOrdering.Application: Chứa các Interface (Repository, Service) và Business Use Cases.
* FoodOrdering.Infrastructure: Cài đặt cụ thể việc lưu trữ (InMemory/EF Core) và gửi thông báo (Email/SMS).
* FoodOrdering.ConsoleApp: Tầng Presentation / Composition Root (chạy ứng dụng console & DI).
* FoodOrdering.Tests: Tầng Unit Test tự động sử dụng xUnit (Arrange-Act-Assert).

## Công nghệ sử dụng

* Ngôn ngữ: C# / .NET
* Testing Framework: xUnit
* Nguyên lý thiết kế: SOLID (SRP, OCP, LSP, ISP, DIP), Clean Architecture, Dependency Injection (DI)

## Hướng dẫn cài đặt và chạy ứng dụng

1. Thiết lập Project References (Mở Terminal tại thư mục gốc của Solution):
dotnet add FoodOrdering.Application reference FoodOrdering.Domain
dotnet add FoodOrdering.Infrastructure reference FoodOrdering.Application
dotnet add FoodOrdering.ConsoleApp reference FoodOrdering.Application
dotnet add FoodOrdering.ConsoleApp reference FoodOrdering.Infrastructure
dotnet add FoodOrdering.Tests reference FoodOrdering.Domain
dotnet add FoodOrdering.Tests reference FoodOrdering.Application
2. Build toàn bộ Solution:
dotnet build
3. Chạy Unit Tests:
dotnet test
4. Chạy ứng dụng Console:
dotnet run --project FoodOrdering.ConsoleApp

## Các tính năng cốt lõi

* Domain Model Validation: Kiểm tra tính hợp lệ của dữ liệu đầu vào ngay tại Entity (Order.Create, kiểm tra tên khách hàng, số tiền và trạng thái đơn hàng).
* Dependency Inversion: Các service tầng Application tương tác thông qua Interface, không phụ thuộc trực tiếp vào tầng Infrastructure.
* Unit Testing: Kiểm thử toàn diện các trường hợp hợp lệ, trường hợp ngoại lệ (Assert.Throws) và giá trị biên.
