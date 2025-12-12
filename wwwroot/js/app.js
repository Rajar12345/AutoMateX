// API Base URL Configuration
const API_BASE_URL = 'https://localhost:7000/api';

// Utility Functions
const Utils = {
    // Show loading spinner
    showLoading: function(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.innerHTML = '<div class="spinner"></div>';
        }
    },

    // Hide loading spinner
    hideLoading: function(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.innerHTML = '';
        }
    },

    // Show alert message
    showAlert: function(message, type = 'info') {
        const alertDiv = document.createElement('div');
        alertDiv.className = `alert alert-${type}`;
        alertDiv.textContent = message;
        alertDiv.style.padding = '15px';
        alertDiv.style.marginBottom = '20px';
        alertDiv.style.borderRadius = '4px';
        alertDiv.style.backgroundColor = type === 'success' ? '#d4edda' : '#f8d7da';
        alertDiv.style.color = type === 'success' ? '#155724' : '#721c24';
        
        document.body.insertBefore(alertDiv, document.body.firstChild);
        
        setTimeout(() => {
            alertDiv.remove();
        }, 3000);
    },

    // Format date
    formatDate: function(dateString) {
        const date = new Date(dateString);
        return date.toLocaleDateString() + ' ' + date.toLocaleTimeString();
    }
};

// API Service
const ApiService = {
    // Generic GET request
    get: async function(endpoint) {
        try {
            const response = await fetch(`${API_BASE_URL}/${endpoint}`);
            if (!response.ok) throw new Error('Network response was not ok');
            return await response.json();
        } catch (error) {
            console.error('GET Error:', error);
            Utils.showAlert('Failed to fetch data', 'danger');
            throw error;
        }
    },

    // Generic POST request
    post: async function(endpoint, data) {
        try {
            const response = await fetch(`${API_BASE_URL}/${endpoint}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(data)
            });
            if (!response.ok) throw new Error('Network response was not ok');
            return await response.json();
        } catch (error) {
            console.error('POST Error:', error);
            Utils.showAlert('Failed to submit data', 'danger');
            throw error;
        }
    },

    // Generic PUT request
    put: async function(endpoint, data) {
        try {
            const response = await fetch(`${API_BASE_URL}/${endpoint}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(data)
            });
            if (!response.ok) throw new Error('Network response was not ok');
            return await response.json();
        } catch (error) {
            console.error('PUT Error:', error);
            Utils.showAlert('Failed to update data', 'danger');
            throw error;
        }
    },

    // Generic DELETE request
    delete: async function(endpoint) {
        try {
            const response = await fetch(`${API_BASE_URL}/${endpoint}`, {
                method: 'DELETE'
            });
            if (!response.ok) throw new Error('Network response was not ok');
            Utils.showAlert('Deleted successfully', 'success');
        } catch (error) {
            console.error('DELETE Error:', error);
            Utils.showAlert('Failed to delete', 'danger');
            throw error;
        }
    }
};

// Requirements Module
const RequirementsModule = {
    // Get all requirements
    getAll: async function() {
        return await ApiService.get('requirements');
    },

    // Create new requirement
    create: async function(requirement) {
        return await ApiService.post('requirements', requirement);
    },

    // Analyze automation potential
    analyze: async function(description) {
        return await ApiService.post('requirements/analyze', description);
    },

    // Render requirements table
    renderTable: function(requirements, tableId) {
        const table = document.getElementById(tableId);
        if (!table) return;

        let html = `
            <table class="table">
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Type</th>
                        <th>Description</th>
                        <th>Status</th>
                        <th>Created Date</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
        `;

        requirements.forEach(req => {
            html += `
                <tr>
                    <td>${req.id}</td>
                    <td>${req.requirementType}</td>
                    <td>${req.description}</td>
                    <td>
                        <span class="badge ${req.isProcessed ? 'badge-success' : 'badge-warning'}">
                            ${req.isProcessed ? 'Processed' : 'Pending'}
                        </span>
                    </td>
                    <td>${Utils.formatDate(req.createdDate)}</td>
                    <td>
                        <button class="btn btn-primary btn-sm" onclick="RequirementsModule.view(${req.id})">View</button>
                        <button class="btn btn-danger btn-sm" onclick="RequirementsModule.delete(${req.id})">Delete</button>
                    </td>
                </tr>
            `;
        });

        html += `
                </tbody>
            </table>
        `;

        table.innerHTML = html;
    },

    // View requirement details
    view: function(id) {
        console.log('Viewing requirement:', id);
        // Implementation for viewing details
    },

    // Delete requirement
    delete: async function(id) {
        if (confirm('Are you sure you want to delete this requirement?')) {
            await ApiService.delete(`requirements/${id}`);
            location.reload();
        }
    }
};

// Module Management
const ModuleManagement = {
    // Get all modules
    getAll: async function() {
        return await ApiService.get('modules');
    },

    // Get data flow
    getDataFlow: async function(moduleId) {
        return await ApiService.get(`modules/dataflow/${moduleId}`);
    },

    // Create new module
    create: async function(module) {
        return await ApiService.post('modules', module);
    }
};

// Automation Tasks
const AutomationTasks = {
    // Get all tasks
    getAll: async function() {
        return await ApiService.get('automationtasks');
    },

    // Create new task
    create: async function(task) {
        return await ApiService.post('automationtasks', task);
    },

    // Import from Excel
    importExcel: async function(file) {
        const formData = new FormData();
        formData.append('file', file);

        try {
            const response = await fetch(`${API_BASE_URL}/automationtasks/import-excel`, {
                method: 'POST',
                body: formData
            });
            if (!response.ok) throw new Error('Upload failed');
            const result = await response.json();
            Utils.showAlert(`Imported ${result.recordsImported} records successfully`, 'success');
            return result;
        } catch (error) {
            console.error('Import Error:', error);
            Utils.showAlert('Failed to import Excel file', 'danger');
            throw error;
        }
    }
};

// File Upload Handler
function handleFileUpload(event) {
    const file = event.target.files;
    if (file) {
        Utils.showLoading('uploadStatus');
        AutomationTasks.importExcel(file)
            .then(result => {
                Utils.hideLoading('uploadStatus');
                console.log('Import result:', result);
            })
            .catch(error => {
                Utils.hideLoading('uploadStatus');
            });
    }
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', function() {
    console.log('Automation API Client Initialized');
    
    // Load requirements if table exists
    const reqTable = document.getElementById('requirementsTable');
    if (reqTable) {
        Utils.showLoading('requirementsTable');
        RequirementsModule.getAll()
            .then(requirements => {
                RequirementsModule.renderTable(requirements, 'requirementsTable');
            })
            .catch(error => {
                Utils.hideLoading('requirementsTable');
            });
    }
});
