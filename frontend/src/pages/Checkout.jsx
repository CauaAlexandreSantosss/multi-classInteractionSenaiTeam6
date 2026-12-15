import { useEffect, useState } from "react";
import { api } from "../services/api";
import { useNavigate } from "react-router-dom";
import { formatarData, formatarHora, formatarPreco } from "../utils/formatar";
import './Checkout.css';

export const Checkout = () => {
    const { idDePagamneto } = useState();
    const [loading, setLoading] = useState(true);
    const [reserva, setReserva] = useState(false);
    const navigate = useNavigate();

    const carregarPagamentos = async () => {
        setLoading(true);
        try {
            setFilme(await api.checkout.buscarPorId(idDePagamneto));
        } catch {
            navigate('/');
            return;
        }
        setLoading(false);
    };

    useEffect(() => {
        carregarPagamentos();
    }, [idDePagamneto]);

    if (loading) return <div className="container detalhe-loading"><p>Carregando...</p></div>;
    if (!filme) return null;

    return (
        <div className="container">
            <h3>Reservas</h3>
            {reserva ? (
                <div className="glass detalhe-card">
                    <div className="glass detalhe-card">
                        <p className="detalhe-titulo">Filme: {filme.titulo}</p>
                        <p className="detalhe-descricao">Data da Reserva: {formatarData(api.data)}</p>
                        <p className="detalhe-descricao">Total: {formatarPreco(api.total)}</p>
                    </div>

                    <div className="glass detalhe-card">
                        <p>Detalhes do pagamento: {idDePagamneto}</p>
                        <p>Data do pagamento: {formatarData(api.data)}</p>
                        <span>{filme.titulo}</span>
                    </div>
                    <div className="glass detalhe-card">
                        <span>Forma de pagamento: {api.formaPagamento}</span>
                        <span>R$ {formatarPreco(api.total)}</span>
                    </div>
                    <button className="btn btn-primary">Concluir Pagamento</button>
                </div>
            ) : (
                <div className="glass detalhe-card">
                    <p className="detalhe-titulo">Nenhuma reserva encontrada.</p>
                </div>
            )}

        </div>
    );
}