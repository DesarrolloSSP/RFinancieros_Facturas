<%@ Page Title="" Language="C#" MasterPageFile="~/Principal.Master" AutoEventWireup="true" CodeBehind="ReporteEgresoFechas.aspx.cs" Inherits="RFinancieros_Facturas.Reportes.ReporteEgresoFechas" %>





<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="container-fluid">


        <div class="row">

            <div class="col-md-3">
                <h5>RFC</h5>
                <asp:TextBox ID="txtRfc" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtRfc" runat="server" ErrorMessage="Ingrese RFC" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
            </div>


            <div class="col-md-3">
                <h5>Fecha inicio</h5>
                <asp:TextBox ID="txtFechaInicio" TextMode="Date" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtFechaInicio" runat="server" ErrorMessage="Fecha inicio" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
            </div>


            <div class="col-md-3">
                <h5>Fecha fín</h5>
                <asp:TextBox ID="txtFechaFin" TextMode="Date" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtFechaFin" runat="server" ErrorMessage="Fecha fin" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
            </div>

            <div class="col-md-3">
                <h5>Estatus</h5>
                <asp:DropDownList ID="ddlEstatus" runat="server" DataSourceID="edsEstatus" DataTextField="estatus" DataValueField="idtcfactura_estatus" AppendDataBoundItems="true" CssClass="form-control">
                    <asp:ListItem Value="-1">--Seleccione--</asp:ListItem>
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="ddlEstatus" runat="server" ErrorMessage="Estatus" InitialValue="-1" ForeColor="Red" ValidationGroup="Save"></asp:RequiredFieldValidator>
            </div>


        </div>



        <div class="row">
            <center>
                <div class="col-md-3">
                    <asp:Button ID="btnVerReporte" runat="server" Text="Descargar Excel" OnClick="btnVerReporte_Click" ValidationGroup="Save" />
                </div>

                <br />
                <div class="col-md-3">
                    <asp:Label ID="lblError" runat="server" Text=""></asp:Label>

                </div>
            </center>

            <br />
            <br />
            <asp:EntityDataSource ID="edsEstatus" runat="server" ConnectionString="name=dbFacturasFinancierosEntities" DefaultContainerName="dbFacturasFinancierosEntities" EnableFlattening="False" EnableUpdate="True" EntitySetName="tcfactura_estatus"></asp:EntityDataSource>







        </div>

    </div>

</asp:Content>
