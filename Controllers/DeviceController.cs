using EquipmentSer.Models;
using EquipmentSer.Repositories;
using EquipmentService.Models;
using EquipmentService.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EquipmentService.Controllers
{
    public class DeviceController : Controller
    {
        private readonly IDeviceRepository _deviceRepository;

        public DeviceController(IDeviceRepository deviceRepository)
        {
            _deviceRepository = deviceRepository;
        }

        // Hiển thị danh sách thiết bị
        public IActionResult Index()
        {
            var devices = _deviceRepository.GetAllDevices();
            return View(devices);
        }

        // Chi tiết thiết bị
        public IActionResult Details(int id)
        {
            var device = _deviceRepository.GetDeviceById(id);
            if (device == null)
            {
                return NotFound(); // Trả về 404 nếu không tìm thấy thiết bị
            }
            return View(device);
        }


        // Tạo mới thiết bị (GET)
        public IActionResult Create() => View();

        // Tạo mới thiết bị (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Device device)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _deviceRepository.AddAsync(device);
                    return RedirectToAction(nameof(Index)); // Điều hướng về trang Index
                }
                catch (Exception ex)
                {
                    // Log the exception (you can use a logging framework or simply write to the console)
                    Console.WriteLine($"Error saving device: {ex.Message}");
                    ModelState.AddModelError(string.Empty, "An error occurred while saving the device.");
                }
            }
            else
            {
                // Log model state errors
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"ModelState Error: {error.ErrorMessage}");
                }
            }

            return View(device); // Trả về form nếu có lỗi
        }

        // Sửa thiết bị (GET)
        public IActionResult Edit(int id)
        {
            var device = _deviceRepository.GetDeviceById(id);
            if (device == null)
            {
                return NotFound();
            }
            return View(device);
        }

        // Sửa thiết bị (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Device device)
        {
            if (id != device.DeviceId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _deviceRepository.UpdateDevice(device);
                    Console.WriteLine("Device updated successfully.");
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Log the exception (you can use a logging framework or simply write to the console)
                    Console.WriteLine($"Error updating device: {ex.Message}");
                    ModelState.AddModelError(string.Empty, "An error occurred while updating the device.");
                }
            }
            else
            {
                // Log model state errors
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"ModelState Error: {error.ErrorMessage}");
                }
            }

            return View(device); // Trả về form nếu có lỗi
        }

        // Xóa thiết bị (GET)
        public IActionResult Delete(int id)
        {
            var device = _deviceRepository.GetDeviceById(id);
            if (device == null)
            {
                return NotFound();
            }
            return View(device);
        }

        // Xóa thiết bị (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var device = _deviceRepository.GetDeviceById(id);
            if (device != null)
            {
                try
                {
                    _deviceRepository.DeleteDevice(id);
                    Console.WriteLine("Device deleted successfully.");
                }
                catch (Exception ex)
                {
                    // Log the exception (you can use a logging framework or simply write to the console)
                    Console.WriteLine($"Error deleting device: {ex.Message}");
                    ModelState.AddModelError(string.Empty, "An error occurred while deleting the device.");
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
