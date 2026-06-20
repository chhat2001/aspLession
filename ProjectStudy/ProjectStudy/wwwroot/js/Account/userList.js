$(document).ready(function () {
    // ដំណើរការ DataTable
    $('#userTable').DataTable({
        processing: true,
        serverSide: false,
        ajax: {
            url: '/Account/GetUsers',
            type: 'GET',
            dataType: 'json',
            error: function (xhr, error, thrown) {
                console.error('Error loading data:', error);
                alert('មិនអាចទាញទិន្នន័យបាន');
            }
        },
        columns: [
            { data: 'id' },
            { data: 'name' },
            { data: 'email' },
            {
                data: 'status',
                render: function (data) {
                    var badge = data === 'Active' ? 'success' : 'danger';
                    return '<span class="badge bg-' + badge + '">' + data + '</span>';
                }
            },
            {
                data: 'id',
                render: function (data, type, row) {
                    return `
                        <button class="btn btn-warning btn-sm me-2" onclick="editUser(${data})">
                            <i class="bi bi-pencil"></i> Edit
                        </button>
                        <button class="btn btn-danger btn-sm" onclick="deleteUser(${data})">
                            <i class="bi bi-trash"></i> Delete
                        </button>
                    `;
                },
                orderable: false,
                searchable: false
            }
        ],
        language: {
            emptyTable: "មិនមានទិន្នន័យ",
            info: "បង្ហាញ _START_ ទៅ _END_ នៃ _TOTAL_ ធាតុ",
            infoEmpty: "បង្ហាញ 0 ទៅ 0 នៃ 0 ធាតុ",
            search: "ស្វែងរក:"
        }
    });
});

// បើក Modal សម្រាប់បន្ថែម User ថ្មី
function openAddModal() {
    $('#userForm')[0].reset();
    $('#userId').val(0);
    $('#modalTitle').text('Add New User');
    $('#userPassword').removeAttr('disabled').attr('required', true);
    $('#userModal').modal('show');
}

// ទាញទិន្នន័យមកដាក់ក្នុង Modal
function editUser(id) {
    $.ajax({
        url: '/Account/GetUser',
        type: 'GET',
        data: { id: id },
        success: function (response) {
            if (response.success) {
                var user = response.data;
                $('#userId').val(user.id);
                $('#userName').val(user.name);
                $('#userEmail').val(user.email);
                $('#userStatus').val(user.status);
                $('#userPassword').val('').removeAttr('required').attr('disabled', true)
                    .attr('placeholder', 'Leave empty to keep current password');
                $('#modalTitle').text('Edit User');
                $('#userModal').modal('show');
            } else {
                alert(response.message || 'មិនអាចទាញទិន្នន័យបាន');
            }
        },
        error: function () {
            alert('មានកំហុសក្នុងការទាញទិន្នន័យ');
        }
    });
}

// បញ្ជូនទិន្នន័យទៅ Save
$('#userForm').submit(function (e) {
    e.preventDefault();

    if (!this.checkValidity()) {
        e.stopPropagation();
        $(this).addClass('was-validated');
        return;
    }

    var formData = {
        Id: $('#userId').val(),
        name: $('#userName').val(),
        Email: $('#userEmail').val(),
        password: $('#userPassword').val(),
        status: $('#userStatus').val()
    };

    // ប្រសិនបើកំពុងកែសម្រួល និង password ទទេ
    if (formData.Id > 0 && !formData.password) {
        delete formData.password;
    }

    $.ajax({
        url: '/Account/SaveUser',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(formData),
        success: function (response) {
            if (response.success) {
                alert(response.message);
                $('#userModal').modal('hide');
                $('#userTable').DataTable().ajax.reload();
                $('#userForm').removeClass('was-validated');
            } else {
                alert(response.message || 'មានកំហុសក្នុងការរក្សាទុក');
            }
        },
        error: function (xhr) {
            alert('មានកំហុសក្នុងការតភ្ជាប់ទៅសេវាកម្ម');
            console.error(xhr.responseText);
        }
    });
});

// មុខងារលុប User
function deleteUser(id) {
    if (confirm('តើអ្នកពិតជាចង់លុបអ្នកប្រើប្រាស់នេះមែនទេ?')) {
        $.ajax({
            url: '/Account/DeleteUser',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(id),
            success: function (response) {
                if (response.success) {
                    alert(response.message);
                    $('#userTable').DataTable().ajax.reload();
                } else {
                    alert(response.message || 'មិនអាចលុបបាន');
                }
            },
            error: function () {
                alert('មានកំហុសក្នុងការលុបទិន្នន័យ');
            }
        });
    }
}

// បិទ Modal ពេលចុច Cancel
$('#userModal').on('hidden.bs.modal', function () {
    $('#userForm')[0].reset();
    $('#userForm').removeClass('was-validated');
});