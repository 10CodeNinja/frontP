$(document).ready(function () {


    $("#btnBuscar").click(function () {
        const id = $("#txtIdentificacion").val();

        if (!id) {
            alert("llena todos los campos");
            return;
        }
        $.ajax({
            url: '/Banco/ObtenerClientePorIdentificacion',
            type: 'GET',
            data: { identificacion : id},
            success: function (e) {
                if (e.success) {
                    console.log(e.clienteCuenta);
                    $("#posicionId").val(e.clienteCuenta.ClienteId)
                } else {
                    console.log(e.mensaje);

                }
            }, error: function (e) {
                console.log(e);
            }
        })
    })


    $("#btnGuardar").click(function () {

        const posicionId = $("#posicionId").val();
        const seleccion = $("#ddlTipo").val();
        const txtMonto = $("#txtMonto").val();
        const txtDescripcion = $("#txtDescripcion").val();

        if (!posicionId || !seleccion || !txtMonto || !txtDescripcion) {
            alert("LLENAR TODOS LOS CAMPOS");
            return;
        }

        if (txtMonto <= 0) {
            alert("Valor no valido");
            return;
        }

        $.ajax({
            url: '/Banco/InsertarTransaccion',
            type: 'POST',
            contentType: "application/json",
            data: {
                cuentaId: posicionId,
                tipoTransaccion: seleccion,
                monto: txtMonto,
                descripcion: txtDescripcion
            },
            success: function (e) {

                if (e.success) {

                    console.log("Saldo anterior:", e.saldoAnterior);
                    console.log("Saldo nuevo:", e.saldoNuevo);

                } else {

                    console.log(e.mensaje);

                }

            },
            error: function (e) {
                console.log(e);
            }
        });

    });




    


})
