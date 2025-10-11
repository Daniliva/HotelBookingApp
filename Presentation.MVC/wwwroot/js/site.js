(document).ready(function () {
    // Hotel Modals
    $('#createHotelModal').on('show.bs.modal', function () {
        $.get('/Hotel/CreateModal', function (data) {
            $('#createHotelModal').replaceWith(data);
        });
    });

    $('.edit-hotel').on('click', function () {
        var id = $(this).data('id');
        $.get('/Hotel/EditModal?id=' + id, function (data) {
            $('#editHotelModal').replaceWith(data);
        });
    });

    $('.delete-hotel').on('click', function () {
        var id = $(this).data('id');
        $('#deleteHotelId').val(id);
        $('#deleteHotelForm').attr('action', '/Hotel/Delete/' + id);
    });

    // Room Modals (similar pattern)
    $('#createRoomModal').on('show.bs.modal', function () {
        $.get('/Room/CreateModal', function (data) {
            $('#createRoomModal').replaceWith(data);
        });
    });

    $('.edit-room').on('click', function () {
        var id = $(this).data('id');
        $.get('/Room/Edit?id=' + id, function (data) {
            $('#editRoomModal').replaceWith(data);
        });
    });

    $('.delete-room').on('click', function () {
        var id = $(this).data('id');
        $('#deleteRoomId').val(id);
        $('#deleteRoomForm').attr('action', '/Room/DeleteConfirmed/' + id);
    });

    // Booking Modals (similar pattern)
    $('#createBookingModal').on('show.bs.modal', function () {
        $.get('/Booking/CreateModal', function (data) {
            $('#createBookingModal').replaceWith(data);
        });
    });

    $('.edit-booking').on('click', function () {
        var id = $(this).data('id');
        $.get('/Booking/EditModal?id=' + id, function (data) {
            $('#editBookingModal').replaceWith(data);
        });
    });

    $('.delete-booking').on('click', function () {
        var id = $(this).data('id');
        $('#deleteBookingId').val(id);
        $('#deleteBookingForm').attr('action', '/Booking/DeleteConfirmed/' + id);
    });
});