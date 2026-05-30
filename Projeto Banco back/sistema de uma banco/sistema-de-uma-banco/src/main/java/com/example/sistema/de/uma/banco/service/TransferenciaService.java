package com.example.sistema.de.uma.banco.service;

import com.example.sistema.de.uma.banco.dto.TransferenciaDto;
import com.example.sistema.de.uma.banco.entity.Conta;
import com.example.sistema.de.uma.banco.entity.Extrato;
import com.example.sistema.de.uma.banco.repository.ContaRepository;

import com.example.sistema.de.uma.banco.repository.ExtratoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

@Service
public class TransferenciaService {

    @Autowired
    private ContaRepository contaRepository;

    @Autowired
    private ExtratoRepository extratoRepository;

    public void transferir(TransferenciaDto dto) {

        Conta origem =
                contaRepository.findByNumeroContaAndAgencia(
                        dto.getContaOrigem(),
                        dto.getAgenciaOrigem()
                );

        Conta destino =
                contaRepository.findByNumeroContaAndAgencia(
                        dto.getContaDestino(),
                        dto.getAgenciaDestino()
                );

        if (origem == null || destino == null) {
            throw new RuntimeException(
                    "Conta ou agência inválida"
            );
        }

        if (dto.getValor() <= 0) {
            throw new RuntimeException(
                    "Valor inválido"
            );
        }

        if (origem.getSaldo() < dto.getValor()) {
            throw new RuntimeException(
                    "Saldo insuficiente"
            );
        }

        // remove da origem
        origem.setSaldo(
                origem.getSaldo() - dto.getValor()
        );

        // adiciona no destino
        destino.setSaldo(
                destino.getSaldo() + dto.getValor()
        );

        contaRepository.save(origem);

        contaRepository.save(destino);

        Extrato extrato = new Extrato();

        extrato.setTipo("TRANSFERENCIA");

        extrato.setContaOrigem(origem.getNumeroConta());

        extrato.setAgenciaOrigem(origem.getAgencia());

        extrato.setNomeOrigem(
                origem.getCliente().getNome()
        );

        extrato.setContaDestino(destino.getNumeroConta());

        extrato.setAgenciaDestino(destino.getAgencia());

        extrato.setNomeDestino(
                destino.getCliente().getNome()
        );

        extrato.setValor(dto.getValor());

        extrato.setDataHora(LocalDateTime.now());

        extratoRepository.save(extrato);
    }
}