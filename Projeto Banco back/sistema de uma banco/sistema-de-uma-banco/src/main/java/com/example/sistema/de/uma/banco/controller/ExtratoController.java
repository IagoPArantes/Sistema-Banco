package com.example.sistema.de.uma.banco.controller;

import com.example.sistema.de.uma.banco.entity.Extrato;
import com.example.sistema.de.uma.banco.repository.ExtratoRepository;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/extrato")
public class ExtratoController {

    @Autowired
    private ExtratoRepository extratoRepository;

    @GetMapping("/{numeroConta}")
    public List<Extrato> buscar(
            @PathVariable String numeroConta
    ) {

        return extratoRepository
                .findByContaOrigemOrContaDestino(
                        numeroConta,
                        numeroConta
                );
    }
}