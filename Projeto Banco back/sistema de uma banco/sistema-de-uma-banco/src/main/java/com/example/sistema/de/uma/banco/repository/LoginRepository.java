package com.example.sistema.de.uma.banco.repository;

import com.example.sistema.de.uma.banco.dto.LoginDto;
import com.example.sistema.de.uma.banco.entity.Login;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.Optional;

public interface LoginRepository extends JpaRepository<Login, Long> {

    // Busca pelo CPF e senha
    Optional<Login> findByCpf(String cpf);
}
